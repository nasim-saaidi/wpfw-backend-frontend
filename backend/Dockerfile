FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY backend_portfolio/backend_portfolio.csproj backend_portfolio/
RUN dotnet restore backend_portfolio/backend_portfolio.csproj
COPY backend_portfolio/ backend_portfolio/
RUN dotnet publish backend_portfolio/backend_portfolio.csproj -c Release -o /app/publish


FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "backend_portfolio.dll"]