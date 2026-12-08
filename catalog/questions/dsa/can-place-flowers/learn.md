## Pattern

A single scan that decides each item from its neighbours, and keeps one bit of memory about the item before.

## Key insight

Planting in the first plot that is free never hurts. The only thing a planted flower changes is that the next plot is blocked, and the scan already knows that. So a left-to-right pass that plants whenever it can gives the most flowers.

## Questions that lead there

1. For one empty plot, what decides whether a flower can go there?
2. Which two plots does that depend on, and what happens at the ends of the row?
3. If you plant here, which plot does that rule out? Does the scan need to look back to know it?
4. Could planting here stop you planting somewhere later that you could have used?
5. So what single fact must the scan carry from one plot to the next?

## Traps

- **Counting empty plots.** Ask whether every empty plot can take a flower. Let them run `packed-row`.
- **Treating the ends as blocked.** Ask what lies beyond the first plot. Let them run `edge-empty-plot`.
- **Checking one side only.** Ask what the plot after this one holds. Let them run `left-check-only`.
- **Zero flowers asked for.** Ask what the answer should be when nothing is needed. Let them run `nothing-asked`.

## Prerequisites

- Arrays and a single pass over them.
- Checking the items next to a position without running off either end.
