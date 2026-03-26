#Dockerfile for EffectiveMobile hello app
FROM mcr.microsoft.com/dotnet/sdk:10.0 as build
WORKDIR /src

COPY hello_app.csproj ./
#Caches restore dependencies
RUN dotnet restore

COPY . ./
# Builds app
RUN dotnet publish -c Release -o /app --no-restore

#Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 as runtime
WORKDIR /app

COPY --from=build /app .

EXPOSE 8080

RUN useradd -m appuser
USER appuser

ENTRYPOINT [ "dotnet", "hello_app.dll" ]