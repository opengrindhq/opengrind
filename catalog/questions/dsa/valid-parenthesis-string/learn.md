## Pattern

Read the text once, left to right, and keep a range of the counts that are still possible instead of trying each choice.

## Key insight

A star moves the count of open brackets up by one, down by one, or not at all. So after a few stars, many counts are possible at once. Only two of them matter: the fewest and the most open brackets that any choice can leave. Every count in between is reachable too, so the two ends decide everything. The count can never go below zero, so the fewest is held at zero. If the most drops below zero, no choice works. At the end the line is balanced when zero is still reachable.

## Questions that lead there

1. How many choices does a string with 40 stars have? Must a search try all of them?
2. Ignore the stars for a moment. What happens to the count of open brackets as you read?
3. A star might be an open bracket or a close bracket. After one star, how many counts are possible?
4. Do you need every count in the range, or only the two ends?
5. When can you stop early with a no?
6. At the end, what must be true about the range?

## Traps

- **Counting only.** Ask whether the order of the brackets matters. Let them run `counts-only-trap`.
- **Every star as an open bracket.** Ask what a star can do when a `)` has nothing to match. Let them run `star-open-trap`.

## Prerequisites

- Counting open brackets while reading a string once.
- Reasoning about every choice in a small set, and keeping only what matters from them.
