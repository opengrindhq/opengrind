## Pattern

One pass that keeps the best result ending at each value. Here it takes two numbers, the longest positive run and the longest negative run.

## Key insight

A new value makes every run ending just before it one longer. It keeps all their signs or flips them all, so the longest run of each sign is all you need. A zero ends every run.

## Questions that lead there

1. Show `question`. The product could be huge. Do you need the product, or only something about it?
2. What decides whether a run with no zero has a positive product?
3. How would you find the longest one with no cleverness at all? Show `every-run`, then step through it.
4. The first run is negative. Why keep stretching it? Look at the step where the best becomes 3.
5. What does the 0 do to every run that reaches it?
6. How many runs is that for 100,000 values?
7. Show `extend` up to the runs ending at the 4. The next value is -1. What happens to each length, and to each sign?
8. Now show the next row, then the one for a positive value. Which run of each sign can never win? Show the last stage.
9. Show `walk`, then step through it. Before each step, ask what the two lengths will be.
10. At the -1, why do the colours of the two old lengths swap?
11. At the 4, why does the negative length stay 0?

## Traps

- **Ignoring the signs.** Ask for the product of a list holding only -7. Let them run `single-negative`.
- **Dropping the first value to fix the sign.** Ask where the negative sits in the run. Let them run `one-negative-in-middle`.
- **Forgetting the reset at zero.** Ask what a run that takes in a 0 multiplies to. Let them run `zero-splits`.
- **Growing a negative run that isn't there.** Ask what a length of 0 means. Let them run `single-negative`.
- **Changing one length too early.** At a negative value, each new length needs the other old one. Let them run `example-1`.

## Prerequisites

- Signs of products: two negatives multiply to a positive.
- A subarray is neighbours only. A subsequence may skip values.
- Walking a list once while keeping a few variables up to date.
