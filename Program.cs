# QA Impact MCP

**Turn a user story into a review of the test steps it affects.** This local demo runs on .NET 10 and uses fictional checkout data and two read-only MCP tools.

## What the demo shows

| Case | Current step | Suggested step | Evidence |
| --- | --- | --- | --- |
| QA-014 | Click **Save**. | Click **Confirm order**. | AC-1 requests the new button label. |
| QA-015 | Open an empty cart. | Unchanged | AC-1 does not change empty-cart behavior. |

## Try it

1. Clone the repository, install the .NET 10 SDK, and run `dotnet build -c Release` from the repository root.
2. Register a local **stdio** server with command `dotnet` and a single argument: the absolute path to `bin/Release/net10.0/QaImpactMcp.dll`. The compiled DLL keeps build output away from the protocol stream.
3. Open this repository as a workspace in OpenCode so it loads [`AGENTS.md`](AGENTS.md). Connect the local server in that workspace.
4. Ask: **Review CHECKOUT-7 against all fictional QA cases. Cite the criterion for each proposed change.**

The MCP tools `get_story` and `list_cases` return the inputs. The agent compares the data and reports proposed changes. To inspect raw tool results, call `get_story` with `{"story_id":"CHECKOUT-7"}` and call `list_cases` without arguments.

The demo requires no Azure DevOps account or company data. Running it through an AI client requires a model configured in that client.
