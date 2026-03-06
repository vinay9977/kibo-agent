FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY KiboAgent.Api/KiboAgent.Api.csproj KiboAgent.Api/
RUN dotnet restore KiboAgent.Api/KiboAgent.Api.csproj

COPY . .
RUN dotnet publish KiboAgent.Api/KiboAgent.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "KiboAgent.Api.dll"]
