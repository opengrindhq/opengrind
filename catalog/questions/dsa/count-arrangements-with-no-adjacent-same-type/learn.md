## Pattern

Counting with a small state: how many of each type are left and which type was placed last, filled from smaller cases upward.

## Key insight

The rule only looks at the last ball. So a row can be grouped by how many of each type it used and which type ended it. Two rows with the same counts and last type can be extended in exactly the same ways, so they can share one entry.

## Questions that lead there

1. Take one ball of each type. How many rows work, and how many of them end in each type?
2. If a row ends in A, what was the ball before it allowed to be?
3. Does the order of the earlier balls matter for what can come next?
4. So what does a row really need to remember about itself?
5. Can you build a bigger count from smaller ones in a fixed order?

## Traps

- **Starting with A.** Ask whether the first ball has to follow anything. Let them run `single-a`.
- **Stopping at one valid row.** One row shows the rule can be met, not how many rows exist. Let them run `mixed-small`.
- **Equal neighbours.** Ask what a row like AAC looks like if the check is skipped. Let them run `two-a-one-c`.
- **Listing every row.** Ask how many rows exist at fifteen of each type. Let them run `all-fifteen`.

## Prerequisites

- Counting arrangements under a simple rule.
- Filling a small table in a fixed order, with base cases.
