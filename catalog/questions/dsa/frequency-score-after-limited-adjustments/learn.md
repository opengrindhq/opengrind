## Pattern

Sort, then slide a window: keep the largest group that the budget can bring to its middle value.

## Key insight

A group is cheapest to make equal at its middle value, because that value lies between every pair taken from the outside in. After sorting, the best group is a run of neighbours. A window over the budget stays over it as it grows, so the left end only moves forward.

## Questions that lead there

1. Show `question`. You may add or subtract. Which columns could end up the same height, and at what height?
2. Take one group of five values. Show `meet-in-the-middle` with only its values. What do the two ends pay between them, if the group meets somewhere between them?
3. Does it matter where between them? Step on to the outer pair, then the inner one.
4. Which height lies between both pairs? What does the middle value itself pay? Show the last stage.
5. Would a good group ever skip a value that lies inside its range? So what should we do with the list first?
6. How would you find the largest group with no cleverness? Show `every-group`, then step through it.
7. The group from place 0 is too dear when it reaches place 5. Could it fit again when it reaches place 6?
8. So what can you carry from one right end to the next? Show `window`, then step through it.
9. What would you need to know to cost a window without walking over it? Show `cost-from-sums`, then step through it.
10. What if every value were lifted to the largest one instead? Show `largest-trap`, then step through it.
11. There is a loop inside a loop. How many moves does each end make in total?

## Traps

- **Meeting at the largest value.** Ask: "What if the largest one came down a little?" Let them run `middle-not-largest`.
- **Forgetting to sort.** Ask: "Are the values before the middle place really the smaller ones?" Let them run `falling-run`.
- **Stopping one short of the budget.** Ask: "Can you spend every operation you are allowed?" Let them run `example-4`.
- **Running totals kept in 32 bits.** In C++ and Java, ask: "How large can the sum of the list get?" Let them run `spread-some-budget`.

## Prerequisites

- Sorting, and a pass over a list with two indices.
- Running totals, and reading the sum of a stretch from two of them.
