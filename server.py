# /// script
# requires-python = ">=3.10"
# dependencies = ["mcp>=1.12,<2"]
# ///
"""Read-only MCP tools backed by fictional checkout QA data."""

from mcp.server.fastmcp import FastMCP

mcp = FastMCP("qa-impact")

STORY = {
    "id": "CHECKOUT-7",
    "title": "Clarify the final checkout action",
    "acceptance_criteria": [
        {"id": "AC-1", "text": "Rename the checkout button from Save to Confirm order."}
    ],
}

CASES = [
    {
        "id": "QA-014",
        "title": "Submit a completed order",
        "steps": [
            {"number": 1, "action": "Click Save.", "expected": "Order confirmation appears."}
        ],
    },
    {
        "id": "QA-015",
        "title": "Show the empty-cart message",
        "steps": [
            {"number": 1, "action": "Open an empty cart.", "expected": "The cart is empty."}
        ],
    },
]


@mcp.tool()
def get_story(story_id: str) -> dict:
    """Read a fictional user story and its acceptance criteria."""
    if story_id.upper() != STORY["id"]:
        raise ValueError(f"Unknown story: {story_id}")
    return STORY


@mcp.tool()
def list_cases() -> list[dict]:
    """List the fictional QA cases, with numbered steps and expected results."""
    return CASES


if __name__ == "__main__":
    mcp.run(transport="stdio")
