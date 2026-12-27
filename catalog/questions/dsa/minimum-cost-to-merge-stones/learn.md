## Pattern

Interval dynamic programming. Work back from the last move, split the stretch into two parts that never touch, and solve short stretches before long ones.

## Key insight

The last move on a stretch always pays for all its stones, whatever came before. Before it, the piles fall into a left part that becomes one pile and a right part that becomes the others. The two never mix, so each part only needs its own least cost.

## Questions that lead there

1. Show `question`. What does one move cost, and how many piles does it take away?
2. Four piles, three at a time: can they ever become one pile? What about five? What is the rule?
3. How would you find the least cost with no cleverness at all? Show `every-order`, then step through it.
4. In those three orders, what did the last move pay each time? Why?
5. How many orders are there for ten piles merged in pairs?
6. Would always making the cheapest move work? Show `cheapest-first`, then step through it. Which stones were paid for three times?
7. Show `last-move` with only the last move. Where did the first of those three piles come from? Now show every split.
8. Which of those splits can't happen, and why? Now show the last stage.
9. What do you do with a stretch of four piles, which stops at two? Does it pay a last move?
10. Which stretches can you fill in at once? Show `stretches`, then step through it. Before each of the longer ones, ask which cells will be read.
11. How do you get the stones in a stretch without adding them up each time?

## Traps

- **Always making the cheapest move.** Ask how often the middle stones get paid for. Let them run `cheapest-move-loses`.
- **Adding the stones to every stretch.** Ask what four piles, three at a time, end as, and which move would pay. Let them run `example-3`.
- **Splitting at every place.** Ask whether two piles on the left can become one pile. Let them run `example-4`.
- **Checking the wrong number for -1.** Ask how many piles must go, not how many there are. Let them run `three-equal-triple`.
- **Forgetting the -1 check.** Without it the code still returns a number. Let them run `example-2`.
- **Filling the rows from the top.** Ask what the top right cell needs. The rows under it must be there first, so go by length. Let them run `example-1`.

## Prerequisites

- Two-dimensional arrays indexed by a start and an end.
- Running totals, to get the sum of a stretch with one subtraction.
- Remainders, to tell when a count can come down to exactly one.
