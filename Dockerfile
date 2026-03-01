FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /source

COPY TaxCalculator.sln .
COPY src/TaxCalculator.API/TaxCalculator.API.csproj                         src/TaxCalculator.API/
COPY src/TaxCalculator.Application/TaxCalculator.Application.csproj         src/TaxCalculator.Application/
COPY src/TaxCalculator.Domain/TaxCalculator.Domain.csproj                   src/TaxCalculator.Domain/
COPY src/TaxCalculator.Infrastructure/TaxCalculator.Infrastructure.csproj   src/TaxCalculator.Infrastructure/
COPY tests/TaxCalculator.Domain.Tests/TaxCalculator.Domain.Tests.csproj     tests/TaxCalculator.Domain.Tests/
COPY tests/TaxCalculator.Application.Tests/TaxCalculator.Application.Tests.csproj tests/TaxCalculator.Application.Tests/
COPY tests/TaxCalculator.Architecture.Tests/TaxCalculator.Architecture.Tests.csproj tests/TaxCalculator.Architecture.Tests/

RUN dotnet restore

COPY . .
RUN dotnet publish src/TaxCalculator.API/TaxCalculator.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Development

EXPOSE 8080

ENTRYPOINT ["dotnet", "TaxCalculator.API.dll"]