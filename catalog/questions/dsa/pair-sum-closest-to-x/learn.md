## Pattern

Two pointers from opposite ends of a sorted list, keeping the best pair seen, where each sum safely drops one value.

## Key insight

Add the smallest and the largest value still in play. If the sum is above x, the largest value can only make sums at least as high with any other partner. If the sum is below x, the smallest value can only make sums at least as low. Either way, that value's closest pair has just been measured, so the value can go.

## Questions that lead there

1. Show `question`. Which pair do you think is closest to 13? Does any pair hit it exactly?
2. How would you find the closest pair with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 100,000 values?
4. Look at the last step of the grid. What happens to the sums along a row? And down a column? Why?
5. Add only the first and the last value. The sum is 17, above 13. Can 16 make a closer sum with any other partner?
6. So what can you do with 16? What would you do if the sum were below 13?
7. Show `walk-in`, then step through it. At each step, what does the grey side stand for?
8. At the third step we drop 2, and 2 is in the answer. Why is that safe?
9. What if we kept only sums at or above 13? Show `below-ignored`, then step through it.
10. When may we stop before the two ends meet? Show `exact-hit`.

## Traps

- **Keeping only sums on one side of x.** Ask whether a sum just under x can be the closest. Let them run `closest-below-trap`.
- **Comparing without the absolute difference.** Ask what sum minus x looks like when every sum is below x. Let them run `example-3`.
- **Returning the last pair added.** Ask which step of the walk had the smallest gap. Let them run `example-4`.
- **Stopping when a gap gets worse.** Ask whether gaps can grow and then shrink again. Let them run `example-1`.
- **Pairing a value with itself.** Ask what happens if the loop also runs when left and right are equal. Let them run `min-size-negative`.
- **Moving the wrong end.** Ask which move can bring a low sum up. Let them run `best-at-ends`.

## Prerequisites

- Sorted lists, and what a larger or smaller value does to a sum.
- Absolute difference as a distance on a number line.
- Keeping the best result seen so far during a loop.
