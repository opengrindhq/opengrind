## Pattern

Fix one of two quantities, work out the other, and use symmetry to search only the small half.

## Key insight

The best array has equal elements: raise the first, then copy it. Swapping how many there are with how big they are keeps the sum and the cost. So only counts up to the square root of `k` need trying.

## Questions that lead there

1. Show `question`. Which operation would you do first, and why?
2. You have two adds and two copies to spend. Which order gives the bigger sum? Show `raise-first`, copies first, then adds first.
3. After all the adds, how big can any element be? So what should the final array look like?
4. Say the array ends with `count` elements of `value` each. How many operations is that?
5. If you fix the count, what is the smallest value that reaches `k`?
6. How would you find the best count with no cleverness? Show `every-count`, then step through it.
7. Two elements of 4 cost four operations. What about four elements of 2?
8. So after trying a small count, which large count is already settled? Show `swap`, then step through it.
9. Where can the loop stop?

## Traps

- **Rounding the value down.** Ask what the final array sums to. Let them run `seven-trap`: the slip returns 3, and the answer is 4.
- **Charging an add for the 1 that is already there.** Ask what the first element starts at. Let them run `example-1`: the slip returns 8, and the answer is 7.
- **Stopping the loop one count short of the root.** Let them run `nine-square`: three elements of 3 are never tried, so the slip returns 5, and the answer is 4.
- **Using only one kind of operation.** Only adds, or only copies, always takes `k - 1`. Let them run `four-square`: that gives 3, and the answer is 2.

## Prerequisites

- Integer division, and rounding it up.
- A single loop that keeps the smallest value seen.
