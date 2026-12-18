# Prompt Log

A log of the AI prompts used to build this project.

- **Tool:** Claude Code (desktop app), model Claude Opus 5.5
- **Prompts:** recorded word for word, in the order they were sent.
- **AI output:** each entry summarizes what the AI produced.
- **Why** and **Kept / changed / rejected:** the bullets already filled in record decisions visible in the session. Lines marked _TODO_ are for your own reasoning.

---

## 1. Plan the API

**Prompt**

> I want to build a C# .net API that exposes an endpoint that takes a stock symbol as a parameter, queries the yahoo finance api (https://query1.finance.yahoo.com/v8/finance/chart/) for the last month of data with an interval of 15 minutes, and returns the data as json that has each day's avg high, avg low, total volume, and date. plan this implementation

**Why I chose this prompt**

- I wanted to give as much context as possible to create and review a plan for implementation with AI. 
- I had an idea for the architecture of the app but left the prompt slightly vague to allow wiggle room to see if Claude would do things differently. 

**AI output**

A plan for a .NET 10 minimal API with these parts:
- a typed Yahoo client that sets a browser User-Agent and retries failed requests
- grouping of the 15-minute bars by the exchange's local date
- skipping bars with missing values
- 5-minute caching
- 400/404/502 error responses
- xUnit tests

It also listed decisions to confirm, including what "avg high" means and that Yahoo's endpoint is unofficial.

**Kept / changed / rejected**

KEPT:
- API initial setup.
- Data retrieval and formatting.
- Endpoint parameter validation.
- Overall implementation of retrieving and returning the data. 
- Testing structure. 

CHANGED:
- How data was returned when using the endpoint. See below prompt. 

---

## 2. Ask to change the plan

**Prompt**

> Change the plan

**Why I chose this prompt**

- I wanted to alter the plan before Claude started implementing. Sometimes when you alter a concept in the plan without explicitly telling Claude to continue editing the plan it will start building leaving no room to alter the plan further. 

**AI output**

The AI asked what to change, with examples: how the daily figures are calculated, the inputs, the response shape, the structure, and extras.

**Kept / changed / rejected**

- n/a

---

## 3. Rename and reorder the response fields

**Prompt**

> i want to change how the data is returned. change date to day, avghigh to highAverage, avgLow to lowAverage, and totalVolume to volume, and return lowAverage before highAverage.

**Why I chose this prompt**

- The data was not in the format requested in the document so I prompted to make them fit as described. 

**AI output**

An updated response format: `day`, `lowAverage`, `highAverage`, `volume`. The AI planned `[JsonPropertyOrder]` attributes so the order is fixed, and added a test that checks the exact JSON field names and order.

**Kept / changed / rejected**

- Kept the new field names and order, plus the test that guards them.

---

## 4. Build the API

**Prompt**

> build it

**Why I chose this prompt**

- The plan now matched the intended design.

**AI output**

The AI built the solution in `src/` and `tests/`: the endpoint, Yahoo client, aggregation, caching and 21 tests, all passing. It ran the API against live Yahoo data:
- AAPL and ^GSPC returned 200 with 22 days each.
- An unknown symbol returned 404.
- An invalid symbol returned 400.

It also pinned two packages to .NET 10 versions, because their latest versions need .NET 11. It pointed out that the first day is usually partial, because Yahoo's one-month window starts partway through a trading day.

**Kept / changed / rejected**

- Kept implementation of API and tests as described in plan. 

---

## 5. Create the GitHub repository

**Prompt**

> create a new github repository for this and make an initial git commit

**Why I chose this prompt**

- Wanted to put project in GitHub. 

**AI output**

The AI set up git with a .NET `.gitignore` and made the initial commit (`d7269fc`). It found that th4tHub CLI wasn't installed and stopped to ask before installing it.

**Kept / changed / rejected**

- Kept the commit.
- Agreed to install the GitHub CLI (see 6).

---

## 6. Install the GitHub CLI

**Prompt**

> Install it

**Why I chose this prompt**

- Answering the AI's question about installing the GitHub CLI with winget.

**AI output**

The AI installed GitHub CLI 2.108.0. It left the GitHub login to the user, since that uses the user's own account.

**Kept / changed / rejected**

- Kept. Logged in to GitHub myself.

---

## 7. Confirm the GitHub login

**Prompt**

> Logged in

**Why I chose this prompt**

- Telling the AI the login was done so it could continue.

**AI output**

The AI created the private repository `makbora/StockAPI` and pushed the commit to it.

**Kept / changed / rejected**

- Kept the repository as private.

---

## 8. Plan the Angular front end

**Prompt**

> I want to build an angular front end to query this api and display the results. the data should be displayed as a range bar chart with the y axis displaying the range of average high and low price and the x axis being each day. if you hover over the bar it will display a popup that shows the values for that day (day, volume, lowAverage, highAverage). Move the C# API into it's own folder titled "server" and implement the front end in a folder titled "client". Plan this implementation

**Why I chose this prompt**

- With the API functioning as I intended it was time to build the front end. I chose angular because it is a framework I am comfortable with and had installed on my machine. 
- Again I wanted to see the design before it started building so I asked to plan so I could verify it would function how I wanted. 
- I also chose to segregate the backend from the frontend to make the project easier to navigate. 

**AI output**

A plan for:
- moving the API into `server/` with `git mv`
- an Angular 22 app in `client/`, using Chart.js floating bars for the range chart and a tooltip for the popup
- a dev proxy to the API, so the API needs no CORS setup
- a page with a symbol search and showing the symbol and time zone
- Vitest tests
- a README

**Kept / changed / rejected**

KEPT:
- Overall design plan

CHANGED:
- Removed usage of the time zone as I thought it was unecessary and not included in the requirements document. 

---

## 9. Ask to change the plan

**Prompt**

> Change the plan

**Why I chose this prompt**

- Same as before. 

**AI output**

The AI asked what to change, with examples: the chart library, the popup, the page layout, how the client connects to the API, structure, and git.

**Kept / changed / rejected**

- n/a

---

## 10. Remove the time zone from the page

**Prompt**

> do not display the timezone it is not necessary

**Why I chose this prompt**

- Including the time zone in the UI was unecessary and not included in the requirements document.

**AI output**

An updated plan: the page shows only the symbol above the chart. The API keeps returning `timezone`, and the client ignores it. The AI offered to remove `timezone` from the API's response too.

**Kept / changed / rejected**

- Kept the time zone is not shown.

---

## 11. Build the front end

**Prompt**

> build it

**Why I chose this prompt**

- The plan now matched the intended design.

**AI output**

The AI built the Angular client:
- symbol search
- Chart.js range bar chart with a hover popup
- "View as table" option below the chart
- light and dark themes
- readable error messages
- 15 tests, all passing

It checked the result in a browser against live AAPL data. The move of `src/` into `server/` was blocked because the API was running from that folder, so the AI asked me to stop it instead of stopping it itself.

**Kept / changed / rejected**

- Kept the implementation as it matched the plan. 
- Changed the steps that Claude took when implementing. I did not want it to commit changes without me verifying them. 

---

## 12. Don't commit before verification (sent during the build)

**Prompt**

> do not commit before I verify the results

**Why I chose this prompt**

- To review the results myself before anything was committed.

**AI output**

The AI replaced its "Commit" step with "Hand over for your review (no commit)".

**Kept / changed / rejected**

- n/a.

---

## 13. Confirm the API was stopped

**Prompt**

> Stopped it

**Why I chose this prompt**

- I had stopped the API that was locking the `src/` folder, so the AI could finish moving it.

**AI output**

The AI moved `src/` into `server/`. The 21 API tests passed from the new location, and it confirmed git would leave out `node_modules` and build output.

**Kept / changed / rejected**

- Kept the new folder layout.

---

## 14. Commit and push the front end

**Prompt**

> commit it and push to github

**Why I chose this prompt**

- Verified the results and was ready to commit.

**AI output**

Commit `98357fe` (the server move plus the Angular client), pushed to GitHub.

**Kept / changed / rejected**

- n/a

---

## 15. Write the README

**Prompt**

> create a readme.md that explains how to run the project

**Why I chose this prompt**

- So that users would be able to run the project themselves as requested by the doc.

**AI output**

The AI found a short README already existed and expanded it rather than adding a second file. The new version covers:
- prerequisites
- running the API and the client in two terminals
- how they connect
- calling the API directly
- tests and the production build
- troubleshooting

It checked the README's commands against the running API, and changed one troubleshooting line it couldn't verify.

**Kept / changed / rejected**

- Kept the changes made to the existing readme. 

---

## 16. Commit and push the README

**Prompt**

> Commit and push

**Why I chose this prompt**

- Answering the AI's question about whether to commit and push the README.

**AI output**

Commit `a70519c`, pushed to GitHub.

**Kept / changed / rejected**

- n/a

