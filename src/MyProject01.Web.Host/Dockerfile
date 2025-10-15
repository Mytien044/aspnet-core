FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ["src/MyProject01.Web.Host/MyProject01.Web.Host.csproj", "src/MyProject01.Web.Host/"]
COPY ["src/MyProject01.Web.Core/MyProject01.Web.Core.csproj", "src/MyProject01.Web.Core/"]
COPY ["src/MyProject01.Application/MyProject01.Application.csproj", "src/MyProject01.Application/"]
COPY ["src/MyProject01.Core/MyProject01.Core.csproj", "src/MyProject01.Core/"]
COPY ["src/MyProject01.EntityFrameworkCore/MyProject01.EntityFrameworkCore.csproj", "src/MyProject01.EntityFrameworkCore/"]
WORKDIR "/src/src/MyProject01.Web.Host"
RUN dotnet restore 

WORKDIR /src
COPY ["src/MyProject01.Web.Host", "src/MyProject01.Web.Host"]
COPY ["src/MyProject01.Web.Core", "src/MyProject01.Web.Core"]
COPY ["src/MyProject01.Application", "src/MyProject01.Application"]
COPY ["src/MyProject01.Core", "src/MyProject01.Core"]
COPY ["src/MyProject01.EntityFrameworkCore", "src/MyProject01.EntityFrameworkCore"]
WORKDIR "/src/src/MyProject01.Web.Host"
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "MyProject01.Web.Host.dll"]
