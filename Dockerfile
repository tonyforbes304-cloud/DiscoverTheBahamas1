FROM microsoft.com AS build
WORKDIR /src
COPY . .
RUN dotnet publish "DiscoverTheBahamas1.csproj" -c Release -o /app/publish

FROM microsoft.com
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "DiscoverTheBahamas1.dll"]