# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project file and restore dependencies
COPY ["WPFW3.csproj", "./"]
RUN dotnet restore "WPFW3.csproj"

# Copy the rest of the source code and publish
COPY . .
RUN dotnet publish "WPFW3.csproj" -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "WPFW3.dll"]