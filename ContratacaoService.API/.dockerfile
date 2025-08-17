# Etapa 1: build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar csproj e restaurar dependências
COPY ContratacaoService/*.csproj ./ContratacaoService/
RUN dotnet restore ContratacaoService/ContratacaoService.csproj

# Copiar todo o código e compilar
COPY ContratacaoService/. ./ContratacaoService/
WORKDIR /src/ContratacaoService
RUN dotnet publish -c Release -o /app

# Etapa 2: runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app ./

EXPOSE 8080
ENTRYPOINT ["dotnet", "ContratacaoService.dll"]
