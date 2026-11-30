FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/VendeAi.Api/VendeAi.Api.csproj src/VendeAi.Api/
COPY src/VendeAi.Shared/VendeAi.Shared.csproj src/VendeAi.Shared/

RUN dotnet restore src/VendeAi.Api/VendeAi.Api.csproj

COPY src/VendeAi.Api/ src/VendeAi.Api/
COPY src/VendeAi.Shared/ src/VendeAi.Shared/

RUN dotnet publish src/VendeAi.Api/VendeAi.Api.csproj \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "VendeAi.Api.dll"]