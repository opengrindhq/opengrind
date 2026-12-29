## Pattern

Binary search on the answer: try a target score, count the fewest moves that reach it, and rule out every target on one side.

## Key insight

Any walk is a straight walk plus bounces, and a bounce helps two neighbouring cells at once. So cells that are not neighbours never share a bounce. The heaviest set of such cells, an independent set, gives the fewest bounces, and one pass over the row finds it.

## Questions that lead there

1. Show `question`. Which walk would you try first, and what does each cell score?
2. Choosing a walk is hard. What if I gave you a target score and asked only how many moves it needs? How often must each cell be landed on?
3. Show `walk`, one stage at a time. What does every walk that reaches all the cells have in common? What does one bounce cost, and whom does it help?
4. Go over the cells from the left. A cell is short, and everything before it is settled. Which neighbour should it bounce with?
5. Where should the walk end? Show `sweep`, then step through it. Why does target 3 fail at one end and fit at another?
6. A target fits. What does that say about every lower one? And when one doesn't fit? Show `halve`, then step through it.
7. Two short cells are not neighbours. Can one bounce help both? So what is the least number of bounces? Show `apart`, one stage at a time.
8. How would you find the heaviest set with no two neighbours in one pass?
9. When the end moves one cell to the right, which cells change how short they are? Show `ends`, then step through it.
10. Why may the two cells beside the split not both be taken?

## Traps

- **Ending every walk on the last cell.** Ask: "What does the trip back across the last gap cost, and who needs it?" Let them run `ends-early-trap`.
- **Counting a bounce for one cell only.** Ask which two cells a bounce lands on. Let them run `example-2`, where adding up every shortage gives 2.
- **Two landings on the last cell.** Ask how often the straight walk lands where it turns round. Let them run `short-row-of-three`.
- **Taking both cells beside the split.** Ask whether one bounce could serve them both. Let them run `example-4`.
- **Rounding the landings down.** Ask whether two landings on a cell worth 4 reach a target of 9. Let them run `example-1`.
- **Totals in 32 bits.** Ask how high the lowest score can go. Let them run `all-max-points-row`.

## Prerequisites

- Binary search on a sorted list.
- Picking items from a row with no two neighbours for the largest sum.
- Totals stored from the left and from the right.
