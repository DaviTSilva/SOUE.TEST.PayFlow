# build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /
COPY ["PayFlow.API/PayFlow.API.csproj", "PayFlow.API/"]
RUN dotnet restore "PayFlow.API/PayFlow.API.csproj"
COPY . .
WORKDIR /PayFlow.API
RUN dotnet publish -c Release -o /app/publish

# runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
ENTRYPOINT ["dotnet", "PayFlow.API.dll"]
