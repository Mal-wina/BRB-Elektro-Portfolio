# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY BRBelektro/BRBelektro.csproj BRBelektro/

RUN dotnet restore BRBelektro/BRBelektro.csproj

COPY BRBelektro/ BRBelektro/

RUN dotnet publish BRBelektro/BRBelektro.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "BRBelektro.dll"]