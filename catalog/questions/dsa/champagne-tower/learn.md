## Pattern

Dynamic programming down a triangle: work out each row's totals from the finished row above it.

## Key insight

A glass keeps one cup and passes on the rest, so what it passes on depends only on the total that arrives. Pour all the cups at once, and settle each glass a single time, from the top row down.

## Questions that lead there

1. Show `question`. If one cup goes into the top glass, how full is it? What if a second cup follows?
2. How would you act this out, one cup after another? Show `cup-by-cup`, then step through it.
3. In that picture, why does the middle glass of row 2 fill before the two beside it?
4. How many walks down the tower is that for a billion cups?
5. Think of the top glass over the whole pour. How much does it keep, and how much does it pass on? Does it matter when each cup came?
6. So what if all 6 cups went in together? Show `all-at-once` and take the first step.
7. Before you split a glass's extra, what must you be sure of? Step on to row 2 and watch when each number appears.
8. A glass gets 0.75 cups. What does it pass on?
9. The glass you were asked about got 2 cups in all. What do you return?

## Traps

- **Dropping the extra below row 1.** Ask what a full glass in row 1 does with its extra. Let them run `spill-below-row-one`.
- **Sending all the extra one way.** Ask whether the glass on the right gets anything. Let them run `left-only-trap`.
- **Passing on less than nothing.** Without `max(0, …)`, a glass that is not full passes on a negative amount. Let them run `example-4`.
- **Returning the total, not the fill.** Ask how much a glass can hold. Let them run `example-1`, where 2 cups arrive.
- **Pouring every cup.** Ask how many cups the limits allow. Let them run `top-large-pour` and see it run out of time.

## Prerequisites

- Lists, and a loop inside a loop.
- Decimal numbers, and why answers are compared with a small tolerance.
