FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ProcessamentoDeAmostras.Core/ProcessamentoDeAmostras.Core.csproj ProcessamentoDeAmostras.Core/
COPY ProcessamentoDeAmostras.Api/ProcessamentoDeAmostras.Api.csproj ProcessamentoDeAmostras.Api/
RUN dotnet restore ProcessamentoDeAmostras.Api/ProcessamentoDeAmostras.Api.csproj

COPY . .
RUN dotnet publish ProcessamentoDeAmostras.Api/ProcessamentoDeAmostras.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 5080
ENTRYPOINT ["dotnet", "ProcessamentoDeAmostras.Api.dll"]
