## Pattern

A window that slides along the array, growing on the right and shrinking on the left, so that each value enters and leaves once.

## Key insight

Every value is at least 1, so a window's product only grows as it grows. Once the product reaches the limit, the left edge has to move. Every window that ends at the current right edge is then counted at once, by its width.

## Questions that lead there

1. If you start a run at one position, when can you stop extending it?
2. Does a run that starts at the same place get bigger or smaller as you extend it?
3. Once the product is too large, which end of the window should change, and why?
4. For a fixed right edge, how many valid runs end there?
5. What if the limit is 1 or less? Can any product be below it?
6. How long does one pass over the array take, and how many times does each value move?

## Traps

- **Using the wrong comparison.** Ask: "Should a product exactly equal to k count?" Let them run `exact-product-trap`.
- **Counting one per right edge.** Ask: "How many runs end at this value?" Let them run `ones-count-trap`.
- **Ignoring a limit of 1 or less.** Ask: "Can any product be below 1?" Let them run `k-one`.

## Prerequisites

- Arrays, and reading a range by its two ends.
- Products of positive whole numbers, and division that comes out exact.
