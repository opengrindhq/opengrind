## Pattern

Split the array into groups by index parity, then sort each group on its own and write it back.

## Key insight

Values at even positions and odd positions never trade places, so each group is an ordinary sort. The only detail that differs is the direction the odd group runs.

## Questions that lead there

1. Can a value at an even position ever end up at an odd position?
2. If the two groups never mix, what smaller problems do you have?
3. What direction does each group need?
4. Once each group is sorted, how do you put the values back in the right places?
5. Would sorting everything together first ever give the right positions?

## Traps

- **The odd direction.** Ask: "Which way do the odd positions run?" Let them run `odd-direction-trap`.
- **Sorting everything together.** Ask: "Does the rule say which values belong at even positions?" Let them run `global-deal-trap`.

## Prerequisites

- Sorting a list in either direction.
- Indexing by position, and the difference between even and odd indices.
