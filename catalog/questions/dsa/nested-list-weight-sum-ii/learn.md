## Pattern

Walk a nested structure one level at a time, carrying a running total down it.

## Key insight

A number counts once for each level from its own depth down to the deepest one. A total that is added at every level counts it that many times, so no second pass is needed.

## Questions that lead there

1. Which numbers should count the most: the ones near the top, or the deepest ones?
2. How would you find the deepest level before weighing anything? How many passes would that take?
3. If a number at depth 2 also counts at depth 3, how many times does it count in total?
4. Can you keep one total that already includes every number seen so far?
5. When you move one level down, what do you add to the total?

## Traps

- **Weighting from the top.** Ask: "Does a number near the top really count more here?" Let them run `skewed-chain`.
- **Empty lists at the bottom.** Ask: "Can an empty list sit deeper than any number?" Let them run `empty-deepest`.

## Prerequisites

- Walking a nested list, with recursion or a queue.
- Carrying a total forward across steps.
