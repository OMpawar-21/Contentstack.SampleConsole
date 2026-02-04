# Contentstack .NET SDK – Sample Console App

This is a **menu-driven** learning/demo console application that uses the Contentstack .NET SDK (Contentstack.Core). You can list content types, query entries, fetch a single entry, or run sync from the menu.

## Prerequisites

- **.NET 6 or later** (or .NET 7) SDK
- A **Contentstack** stack with:
  - **API Key**
  - **Delivery Token** (for Content Delivery API)
  - **Environment** (e.g. `production` or `development`)
- At least one **Content Type** with some published **entries** (e.g. blog, page)

## Setup

Set the following environment variables. Do **not** commit real credentials.

| Variable | Required | Description |
|----------|----------|-------------|
| `CONTENTSTACK_API_KEY` | Yes | Stack API key |
| `CONTENTSTACK_DELIVERY_TOKEN` | Yes | Delivery token for the stack |
| `CONTENTSTACK_ENVIRONMENT` | Yes | Environment name (e.g. `production`) |
| `CONTENTSTACK_HOST` | No | API host (defaults to SDK host if not set) |
| `CONTENTSTACK_CONTENT_TYPE` | No | Content type UID to query (defaults to first from list) |
| `CONTENTSTACK_ENTRY_UID` | No | Entry UID to fetch (defaults to first from query) |

Example (bash):

```bash
export CONTENTSTACK_API_KEY=your_api_key
export CONTENTSTACK_DELIVERY_TOKEN=your_delivery_token
export CONTENTSTACK_ENVIRONMENT=production
```

## Run

From the repository root:

```bash
dotnet run --project Contentstack.SampleConsole
```

Or from this directory:

```bash
cd Contentstack.SampleConsole
dotnet run
```

## Menu options

After you run the app, a menu is shown. Enter 1–5 to choose:

1. **List content types** – Calls the Content Types API and prints UID and title of each content type.
2. **Query entries** – Prompts for a content type UID (or press Enter to try content types until one has entries). Queries up to 10 entries (locale `en-us`) and prints UID and title.
3. **Fetch single entry** – Prompts for content type UID and entry UID, then fetches and prints that entry.
4. **Sync** – Calls the Sync API and prints total count.
5. **Exit** – Exits the application.

## Troubleshooting

- **Missing env vars** – You’ll see: `Missing required environment variables: ...` and an exit code 1. Set `CONTENTSTACK_API_KEY`, `CONTENTSTACK_DELIVERY_TOKEN`, and `CONTENTSTACK_ENVIRONMENT`.
- **Contentstack error** – Invalid token, wrong environment, or network issues will throw; the app prints `Contentstack error: ...` and exits with code 1.
- **No content type / no entries** – If the stack has no content types or no entries for the chosen type, the sample will print empty or “(none returned)”. Create and publish at least one content type and entry in the Contentstack UI.
