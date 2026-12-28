FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["MiniJira.Api/MiniJira.Api.csproj", "MiniJira.Api/"]
RUN dotnet restore "MiniJira.Api/MiniJira.Api.csproj"

COPY MiniJira.Api/ MiniJira.Api/
RUN dotnet publish "MiniJira.Api/MiniJira.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

RUN mkdir -p /app/logs && chown -R $APP_UID:$APP_UID /app/logs

COPY --from=build /app/publish .
USER $APP_UID

EXPOSE 8080
ENTRYPOINT ["dotnet", "MiniJira.Api.dll"]