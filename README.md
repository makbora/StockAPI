# StockAPI

Shows each trading day's average low to average high price for a stock over the last month, as a range bar chart.

- **`server/`**: ASP.NET Core (.NET 10) API. `GET /api/stocks/{symbol}/daily-summary` fetches one month of 15-minute bars from Yahoo Finance and returns, per day, `day`, `lowAverage`, `highAverage` and `volume`.
- **`client/`**: Angular 22 app with a Chart.js range bar chart. Hovering a day shows its day, volume, low average and high average.

## Requirements

- .NET 10 SDK
- Node.js 22 or later, npm

## Run it

Start the API (listens on `http://localhost:5016`):

```powershell
cd server
dotnet run --project src/StockApi --launch-profile http
```

In a second terminal, start the client:

```powershell
cd client
npm install
npm start
```

Open http://localhost:4200 and search for a symbol such as `AAPL`, `MSFT` or `^GSPC`.

In development the Angular dev server forwards `/api` requests to the API (see `client/proxy.conf.json`), so the API needs no CORS setup.

## Tests

```powershell
cd server
dotnet test
```

```powershell
cd client
npx ng test --watch=false
```
