(function () {
    // ---- Call AppService (GET/POST linh hoạt) ----
    function bookApi(method, payload, query, verb) {
        const v = (verb || 'POST').toUpperCase();
        const params = new URLSearchParams(query || {});
        if (v === 'GET' && payload) {
            Object.keys(payload).forEach(k => params.append(k, payload[k]));
        }
        const qs = params.toString() ? ('?' + params.toString()) : '';
        return abp.ajax({
            url: abp.appPath + 'api/services/app/Book/' + method + qs,
            type: v,
            contentType: 'application/json; charset=UTF-8',
            data: v === 'GET' ? null : JSON.stringify(payload || {})
        });
    }

    // ---- Render table ----
    function esc(s) { return (s ?? '').toString().replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/"/g, '&quot;'); }
    function rowHtml(b) {
        const id = b.id, title = esc(b.title), author = esc(b.author);
        const price = b.price ?? '';
        const publish = (b.publishDate || '').toString().substring(0, 10);
        return `
      <tr>
        <td>${id}</td>
        <td>${title}</td>
        <td>${author}</td>
        <td>${price}</td>
        <td>${publish}</td>
        <td class="d-flex gap-1">
          <button type="button" class="btn btn-sm btn-secondary js-edit"
                  data-id="${id}" data-title="${title}" data-author="${author}"
                  data-price="${price}" data-publish="${publish}">Edit</button>
          <button type="button" class="btn btn-sm btn-danger js-del" data-id="${id}">Del</button>
        </td>
      </tr>`;
    }
    function render(list) { document.getElementById('books-body').innerHTML = (list || []).map(rowHtml).join(''); }

    // ---- Load (GET GetAll) ----
    async function loadList() {
        try {
            const kw = document.getElementById('keyword')?.value || '';
            const paging = { maxResultCount: 1000, skipCount: 0, sorting: 'Id desc' };
            const res = await bookApi('GetAll', paging, kw ? { keyword: kw } : null, 'GET');
            const items = res?.result?.items ?? res?.items ?? res ?? [];
            render(items);
        } catch (err) {
            console.error('GetAll failed:', err);
            abp.message.error((err && err.message) || 'Load failed');
        }
    }

    // ---- Wire "Load" button ----
    const btn = document.getElementById('btn-load-controller');
    if (btn) {
        btn.id = 'btn-load-api';
        btn.textContent = 'Load (API Service)';
        btn.addEventListener('click', function (e) { e.preventDefault(); loadList(); });
    }

    // ---- Create (POST Create) ----
    const createForm = document.querySelector('form[asp-action="Create"]');
    if (createForm) {
        createForm.addEventListener('submit', async (e) => {
            e.preventDefault();
            const fd = new FormData(createForm);
            const payload = {
                title: fd.get('Title'),
                author: fd.get('Author'),
                price: parseFloat(fd.get('Price') || 0),
                publishDate: fd.get('PublishDate')
            };
            await bookApi('Create', payload);
            createForm.reset();
            await loadList();
        });
    }

    // ---- Edit modal open ----
    const modalEl = document.getElementById('editModal');
    let bsModal;
    function ensureModal() { if (!bsModal) bsModal = new bootstrap.Modal(modalEl); return bsModal; }
    document.addEventListener('click', function (e) {
        const b = e.target.closest('.js-edit'); if (!b) return;
        document.getElementById('edit-id').value = b.dataset.id;
        document.getElementById('edit-title').value = b.dataset.title || '';
        document.getElementById('edit-author').value = b.dataset.author || '';
        document.getElementById('edit-price').value = b.dataset.price || '';
        document.getElementById('edit-publish').value = b.dataset.publish || '';
        ensureModal().show();
    });

    // ---- Update (POST Update) ----
    const editForm = modalEl?.querySelector('form[asp-action="Update"]');
    if (editForm) {
        editForm.addEventListener('submit', async (e) => {
            e.preventDefault();
            const fd = new FormData(editForm);
            const id = parseInt(fd.get('id'), 10);
            const input = {
                title: fd.get('Title'),
                author: fd.get('Author'),
                price: parseFloat(fd.get('Price') || 0),
                publishDate: fd.get('PublishDate')
            };
            await bookApi('Update', { id, input }); // (int id, CreateUpdateBookDto input)
            ensureModal().hide();
            await loadList();
        });
    }

    // ---- Delete (POST Delete) ----
    document.addEventListener('click', async (e) => {
        const del = e.target.closest('.js-del'); if (!del) return;
        if (!confirm('Delete this book?')) return;
        const id = parseInt(del.dataset.id, 10);
        await bookApi('Delete', { id });
        await loadList();
    });

    // Không auto-load để tránh popup lỗi khi chưa đăng nhập/quyền
    // loadList();
})();
