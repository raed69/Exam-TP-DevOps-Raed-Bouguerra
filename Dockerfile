FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/CompanyProjectsApi/CompanyProjectsApi.csproj src/CompanyProjectsApi/

RUN dotnet restore src/CompanyProjectsApi/CompanyProjectsApi.csproj

COPY . .

RUN dotnet publish src/CompanyProjectsApi/CompanyProjectsApi.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "CompanyProjectsApi.dll"]