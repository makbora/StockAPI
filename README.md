# StockAPI

A web app that charts how a stock traded each day over the last month.

Enter a symbol such as `AAPL` and the page draws a **range bar chart**: one bar per trading day, running from that day's average low price to its average high price. Hover over a bar to see the day, volume, low average and high average.

The project has two parts:

| Folder | What it is | Runs on |
|---|---|---|
| [`server/`](server) | ASP.NET Core (.NET 10) API. Fetches one month of 15-minute price data from Yahoo Finance and summarizes it per day. | http://localhost:5016 |
| [`client/`](client) | Angular 22 web app that calls the API and draws the chart with Chart.js. | http://localhost:4200 |

## Prerequisites

Install these once:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js](https://nodejs.org/) 22 or later (includes npm)

Check that they're on your PATH:

```powershell
dotnet --version
node --version
npm --version
```

`dotnet` should report 10.x, and `node` 22 or later.

## Running the project

The API and the client run as two separate processes, so use **two terminals**.

### 1. Start the API

```powershell
cd server
dotnet run --project src/StockApi --launch-profile http
```

Wait for `Now listening on: http://localhost:5016`. Leave this terminal open.

### 2. Start the client

In a second terminal:

```powershell
cd client
npm install
npm start
```

`npm install` is only needed the first time, and again after the client's dependencies change. Wait for the line showing `http://localhost:4200/`.

### 3. Open the app

Go to http://localhost:4200 and search for a symbol, for example:

- `AAPL`, `MSFT`, `NVDA` (stocks)
- `^GSPC` (S&P 500 index)
- `BRK-B` (symbols with punctuation work too)

Click **View as table** under the chart to see the same numbers as a table.

### Stopping

Press `Ctrl+C` in each terminal.

## How the two parts connect

The browser only talks to the client at `localhost:4200`. The Angular dev server forwards every request under `/api` to the API at `localhost:5016`, as set in [`client/proxy.conf.json`](client/proxy.conf.json). Because of this, the API needs no CORS setup during development.

If you change the API's port in [`launchSettings.json`](server/src/StockApi/Properties/launchSettings.json), change the `target` in `proxy.conf.json` to match.

## Using the API directly

You can call the API without the client:

```powershell
Invoke-RestMethod http://localhost:5016/api/stocks/AAPL/daily-summary | ConvertTo-Json -Depth 3
```

Example response, shortened:

```json
{
  "symbol": "AAPL",
  "timezone": "America/New_York",
  "days": [
    { "day": "2026-11-19", "lowAverage": 348.4876, "highAverage": 350.1065, "volume": 30646069 }
  ]
}
```

| Field | Meaning |
|---|---|
| `day` | Trading day, in the exchange's own time zone |
| `lowAverage` | Average of that day's 15-minute lows |
| `highAverage` | Average of that day's 15-minute highs |
| `volume` | Total shares traded that day |

Errors come back as JSON problem details:

| Status | When |
|---|---|
| `400` | The symbol isn't valid (1–15 letters, digits, `.`, `-`, `^` or `=`) |
| `404` | Yahoo Finance has no data for the symbol |
| `502` | Yahoo Finance couldn't be reached or returned an error |

Results are cached for 5 minutes per symbol. In Development, the OpenAPI description is at http://localhost:5016/openapi/v1.json. Sample requests are in [`StockApi.http`](server/src/StockApi/StockApi.http), which Visual Studio, Rider and VS Code (with the REST Client extension) can run.

## Running the tests

API tests (xUnit):

```powershell
cd server
dotnet test
```

Client tests (Vitest):

```powershell
cd client
npx ng test --watch=false
```

## Building the client for production

```powershell
cd client
npm run build
```

The output goes to `client/dist/client/browser`. In production there's no dev proxy, so the built files must be served from the same address as the API, or the API needs a CORS policy that allows the client's address.

## Troubleshooting

| Problem | Fix |
|---|---|
| The page says "Can't reach the API" or "Something went wrong (HTTP …)" right after you search | The API isn't running, or isn't on port 5016. Start it as in step 1. |
| "Yahoo Finance is unavailable right now" | Yahoo is rate-limiting or down. Wait a minute and try again. |
| `Failed to bind to address http://127.0.0.1:5016: address already in use` | Another copy of the API is still running. Stop it, or find it with `Get-Process StockApi`. |
| Port 4200 is already in use | Stop the other process, or run `npx ng serve --port 4300` and open that port instead. |
| The first day has much lower volume than the others | Expected. Yahoo's one-month window usually starts partway through a trading day. |

## Note on the data source

The API uses Yahoo Finance's public chart endpoint (`query1.finance.yahoo.com/v8/finance/chart`). It isn't an official, documented API: Yahoo can change it or limit requests without notice.
