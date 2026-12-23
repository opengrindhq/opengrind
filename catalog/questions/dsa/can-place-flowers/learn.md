## Pattern

A greedy scan: decide each plot once, from its two neighbours, and never go back.

## Key insight

Planting in the first plot that has room never costs a flower. Any plan that skips that plot can move its first flower there and stay valid.

## Questions that lead there

1. Show `question`. What decides whether one empty plot can take a flower?
2. What about the first plot, which has nothing before it, and the last?
3. How would you find the most flowers with no cleverness at all? How many sets of plots is that?
4. Look at a row of five empty plots. Show `plant-early` with only its first row. This plan skips plot 0. Can its first flower move there without touching another?
5. Show the rest of `plant-early`. Did moving it cost anything? What did it open up?
6. So what should the scan do at the first plot with room? Show `scan`, then step through it.
7. Stop at plot 5. Which flower shuts it, and was that flower in the row we were given?
8. So what must the scan remember about the plot it just passed?
9. Is checking the plot before enough? Show `one-side`, then step through it.
10. Once the scan ends, how does the count answer the question for `n`?

## Traps

- **Looking only at the plot before.** Ask: "What does the plot after this one hold?" Let them run `left-check-only`.
- **Counting empty plots.** Ask whether every empty plot can take a flower. Let them run `packed-row`.
- **Treating the ends as shut.** Ask what lies past the first plot. Let them run `edge-empty-plot`.
- **Stopping only on an exact count.** Ask what to answer when more flowers fit than were asked for. Let them run `example-1`.
- **Zero flowers asked for.** Ask what the answer is when nothing is needed. Let them run `nothing-asked`.

## Prerequisites

- Arrays and a single pass over them.
- Checking the items next to a position without running off either end.
