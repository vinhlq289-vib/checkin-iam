FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["src/IAM.Admin.Api/IAM.Admin.Api.csproj", "src/IAM.Admin.Api/"]
COPY ["src/IAM.Admin.EntityFramework.Shared/IAM.Admin.EntityFramework.Shared.csproj", "src/IAM.Admin.EntityFramework.Shared/"]
COPY ["src/IAM.Admin.EntityFramework.SqlServer/IAM.Admin.EntityFramework.SqlServer.csproj", "src/IAM.Admin.EntityFramework.SqlServer/"]
COPY ["src/IAM.Shared/IAM.Shared.csproj", "src/IAM.Shared/"]
COPY ["src/IAM.Admin.EntityFramework.PostgreSQL/IAM.Admin.EntityFramework.PostgreSQL.csproj", "src/IAM.Admin.EntityFramework.PostgreSQL/"]
COPY ["src/IAM.Admin.EntityFramework.MySql/IAM.Admin.EntityFramework.MySql.csproj", "src/IAM.Admin.EntityFramework.MySql/"]
RUN dotnet restore "src/IAM.Admin.Api/IAM.Admin.Api.csproj"
COPY . .
WORKDIR "/src/src/IAM.Admin.Api"
RUN dotnet build "IAM.Admin.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "IAM.Admin.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
ENTRYPOINT ["dotnet", "IAM.Admin.Api.dll"]