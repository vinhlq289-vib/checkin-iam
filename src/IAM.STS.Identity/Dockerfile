FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["src/IAM.STS.Identity/IAM.STS.Identity.csproj", "src/IAM.STS.Identity/"]
COPY ["src/IAM.Admin.EntityFramework.Shared/IAM.Admin.EntityFramework.Shared.csproj", "src/IAM.Admin.EntityFramework.Shared/"]
COPY ["src/IAM.Shared/IAM.Shared.csproj", "src/IAM.Shared/"]
RUN dotnet restore "src/IAM.STS.Identity/IAM.STS.Identity.csproj"
COPY . .
WORKDIR "/src/src/IAM.STS.Identity"
RUN dotnet build "IAM.STS.Identity.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "IAM.STS.Identity.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
ENTRYPOINT ["dotnet", "IAM.STS.Identity.dll"]