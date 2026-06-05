FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY src/LocalReviewClaw.Api/LocalReviewClaw.Api.csproj src/LocalReviewClaw.Api/
COPY src/LocalReviewClaw.Application/LocalReviewClaw.Application.csproj src/LocalReviewClaw.Application/
COPY src/LocalReviewClaw.Domain/LocalReviewClaw.Domain.csproj src/LocalReviewClaw.Domain/
COPY src/LocalReviewClaw.Infrastructure/LocalReviewClaw.Infrastructure.csproj src/LocalReviewClaw.Infrastructure/
RUN dotnet restore src/LocalReviewClaw.Api/LocalReviewClaw.Api.csproj

COPY . .
RUN dotnet publish src/LocalReviewClaw.Api/LocalReviewClaw.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "LocalReviewClaw.Api.dll"]
