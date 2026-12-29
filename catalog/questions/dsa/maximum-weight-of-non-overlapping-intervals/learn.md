## Pattern

Choose a few intervals that never overlap, for the largest total weight. Fill one row of best totals for each pick allowed.

## Key insight

In order of right end, the intervals that end before another one starts are always the first few. So taking an interval as the last pick means adding its weight to one saved total: the best from those first few, with one pick fewer.

## Questions that lead there

1. Show `question`. Which bars could you pick together, and why do the two that meet at one point clash?
2. How many groups of four are there among 50,000 intervals? Can we try them all?
3. What if you always take the heaviest interval that fits? Show `heaviest`, then step through it.
4. Suppose you know the last pick, going left to right. What must be true of every other pick?
5. Show `before`, then step through it. Where do the green boxes always sit, and why?
6. So what single number do you need for each interval, and how would you find it quickly?
7. Show `rounds` at its start. What does one box of the lower grid mean?
8. Step to the first take row, then the second. Which box does the blue interval add, and why from the row above?
9. Step on. Why does a box sometimes repeat the one on its left?
10. Where is the answer, and why do we stop after four rounds?

## Traps

- **Taking the heaviest interval first.** Ask: "What does that one interval block?" Let them run `example-4`.
- **Letting two intervals meet at a point.** Ask: "Are both ends included?" Let them run `touching-pair`.
- **Adding to the row being filled.** Ask: "How many picks has that total already used?" Let them run `unit-row`.
- **Sorting by left end.** Then the ones that end in time are no longer the first few. Ask where a long early interval lands, and let them run `nested-entries`.
- **Adding weights in 32 bits.** In C++ or Java, ask how large four weights can get together. Let them run `big-random`.

## Prerequisites

- Sorting a list of triples by one of the numbers.
- Finding how many values in a sorted list are below a given one.
- Filling a grid where each box is worked out from earlier ones.
