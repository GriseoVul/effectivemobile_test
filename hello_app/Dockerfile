#Dockerfile for EffectiveMobile hello app
FROM mcr.microsoft.com/dotnet/sdk:10.0 as build
WORKDIR /src

COPY hello_app.csproj ./
#Caches restore dependencies
RUN dotnet restore

COPY . ./
# Builds app
RUN dotnet publish -c Release -o /app --no-restore --no-cache
#Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 as runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:5000

RUN apt-get update && \
    apt-get install -y curl --no-install-recommends \
    && apt-get clean \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app .

EXPOSE 5000

HEALTHCHECK --interval=30s --timeout=30s --start-period=5s --retries=3 \
    CMD curl -f "http://localhost:5000/health" || exit 1

RUN useradd -m appuser
USER appuser

ENTRYPOINT [ "dotnet", "hello_app.dll" ]