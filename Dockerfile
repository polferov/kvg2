FROM alpine/git AS get-hash
WORKDIR /app
COPY .git .git
RUN git rev-parse HEAD > /hash

FROM node:alpine AS frontend-build 
WORKDIR /build/frontend
COPY frontend/package.json .
RUN npm i
COPY --from=get-hash /hash /hash
COPY types.ts ..
COPY frontend/ ./
RUN sed -i "s/::COMMIT::/$(cat /hash)/g" src/routes/settings/+page.svelte
RUN sed -i "s/::DATE::/$(date)/g" src/routes/settings/+page.svelte
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend-build
WORKDIR /source
COPY Backend/Backend.csproj Backend/Backend.csproj
WORKDIR /source/Backend
RUN dotnet restore
COPY Backend .
RUN dotnet publish -c release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=backend-build /app ./
COPY --from=frontend-build /build/frontend/build wwwroot
RUN mkdir data
ENV DOTNET_URLS=http://+:8000
ENTRYPOINT ["dotnet", "Backend.dll"]