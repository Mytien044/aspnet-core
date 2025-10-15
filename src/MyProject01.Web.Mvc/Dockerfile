FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

RUN dotnet tool install -g Microsoft.Web.LibraryManager.Cli
RUN ln -s ~/.dotnet/tools/libman /usr/local/bin/libman

WORKDIR /src
COPY ["src/MyProject01.Web.Mvc/MyProject01.Web.Mvc.csproj", "src/MyProject01.Web.Mvc/"]
COPY ["src/MyProject01.Web.Core/MyProject01.Web.Core.csproj", "src/MyProject01.Web.Core/"]
COPY ["src/MyProject01.Application/MyProject01.Application.csproj", "src/MyProject01.Application/"]
COPY ["src/MyProject01.Core/MyProject01.Core.csproj", "src/MyProject01.Core/"]
COPY ["src/MyProject01.EntityFrameworkCore/MyProject01.EntityFrameworkCore.csproj", "src/MyProject01.EntityFrameworkCore/"]
WORKDIR "/src/src/MyProject01.Web.Mvc"
RUN dotnet restore 

WORKDIR /src
COPY ["src/MyProject01.Web.Mvc", "src/MyProject01.Web.Mvc"]
COPY ["src/MyProject01.Web.Core", "src/MyProject01.Web.Core"]
COPY ["src/MyProject01.Application", "src/MyProject01.Application"]
COPY ["src/MyProject01.Core", "src/MyProject01.Core"]
COPY ["src/MyProject01.EntityFrameworkCore", "src/MyProject01.EntityFrameworkCore"]
WORKDIR "/src/src/MyProject01.Web.Mvc"
RUN libman restore
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "MyProject01.Web.Mvc.dll"]
