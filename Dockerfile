FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["src/OnesShotSqid/OnesShotSqid.csproj", "src/OnesShotSqid/"]
RUN dotnet restore "src/OnesShotSqid/OnesShotSqid.csproj"
COPY . .
RUN dotnet publish "src/OnesShotSqid/OnesShotSqid.csproj" -c Release -o /common-dlls

FROM scratch
COPY --from=build /common-dlls /common-dlls