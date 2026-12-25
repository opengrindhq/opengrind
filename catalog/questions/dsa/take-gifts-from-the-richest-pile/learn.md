## Pattern

Take the largest item again and again from a collection that changes after each take. Scan when the list is short, and use a max-heap when it is long.

## Key insight

Each second needs one fact, which pile is the biggest, and changes one pile. A max-heap keeps the biggest pile in front and takes the shrunk pile back in O(log n), so it never has to read them all.

## Questions that lead there

1. Show `question`. Which pile shrinks first, and what does it become?
2. Which pile is picked next, and why isn't it the same one?
3. How would you find the biggest pile with no cleverness at all? Show `scan`, then step through it. Before each step, ask which pile will be picked.
4. In the last second, which pile was picked? Had it been picked before?
5. So could we put the piles in order once and go along the row? Ask for a guess, then step through `order-once`.
6. Compare one row of `scan` with the next. How many numbers changed, and how many did we read?
7. What does a second need to know about the piles it doesn't pick?
8. What would you want to have in front of you each second? Show `front-pile` at its start. Is that heap in order?
9. Step through it. Before each step, ask which pile comes out, and whether the shrunk one goes back to the front.
10. What happens to a pile of 1 when it is picked?

## Traps

- **Shrinking each pile only once.** Ask: "After the 100 shrinks, which pile is the biggest?" Let them run `recycle-trap`.
- **Shrinking the same pile every second.** Ask whether the first pick is still the biggest. Let them run `example-1`.
- **Rounding to the nearest number.** The square root is rounded down, never up. Let them run `example-2`.
- **A heap with the smallest pile on top.** Ask which end their language's heap gives back first. Let them run `example-1`.

## Prerequisites

- Finding the largest number in a list with one loop.
- What a heap does: it gives back its top item, and takes in a new one, in O(log n) time.
- Square roots, and rounding down.
