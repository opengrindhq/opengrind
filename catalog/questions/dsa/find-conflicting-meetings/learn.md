## Pattern

Sort the meetings by start time, then sweep once and remember which one has the latest end so far.

## Key insight

One partner is enough, so ask only the likeliest ones. Among the meetings that start earlier, that is the one that ends last. Among those that start later, it is the next one to start. If neither overlaps this meeting, nobody does.

## Questions that lead there

1. Show `question`. When do two meetings conflict, in terms of their starts and ends? What if one ends just as the other starts?
2. How would you answer it with no cleverness at all? Show `every-pair`, then step through it.
3. Which row of the grid cost the most, and why? How many checks is that for 100,000 meetings with no conflicts?
4. Do we need all the partners of a meeting, or one?
5. Show `two-to-ask` with meeting 0 alone, then those that start before it. What must be true of one of them for it to overlap meeting 0? Which one has the best chance?
6. Now show those that start after it. What must be true this time, and which one has the best chance?
7. In what order should we take the meetings to have both of those ready?
8. Show `sweep`, then step through it. Before each step, ask: does the meeting that ends last run into the shaded time?
9. When we take a new meeting, when does it become the one that ends last?
10. What goes wrong if we never look ahead? Show `only-back`, then step through it.

## Traps

- **Never looking ahead.** Ask: "When the first meeting is taken, whom is there to ask?" Let them run `trap-later-start`, then show the picture of the walk that never looks ahead.
- **Asking only the meeting just before.** Ask: "What if a long meeting started early and is still going?" Let them run `trap-chain`.
- **Counting a touch as a conflict.** Ask: "How long do they overlap if one ends at 2 and the other starts at 2?" Let them run `two-touch`.
- **Answering with positions in the sorted order.** Ask: "Which list do the numbers in the answer refer to?" Let them run `trap-nested`.

## Prerequisites

- Sorting a list of indexes by a value each one points to.
- Keeping the largest value seen, and where it was, while walking a list once.
