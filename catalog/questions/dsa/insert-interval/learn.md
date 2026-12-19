## Pattern

One walk over a sorted list in three parts: copy what lies before the new interval, merge the run that shares a point with it, copy what lies after.

## Key insight

The list is sorted by start and no two of its intervals share a point, so the ends rise along the list too. The intervals the new one reaches therefore sit next to each other, in one run. Everything before the run ends too early, and everything after it starts too late, so neither needs merging.

## Questions that lead there

1. Show `question`. Which bars does the new interval reach, and how can you tell from the numbers?
2. With no cleverness at all, how would you do it? Show `add-and-sort`, then step through it. Before each step, ask: does this bar join the last group, or start a new one?
3. What did that cost, and what part of the work was wasted? The list came sorted already.
4. Look at `question` again. In a sorted list with no overlaps, can the bars the new one reaches have a bar between them that it doesn't reach?
5. Which bars can be copied as they are, before you meet the first one that shares a point? What test tells you a bar is one of them?
6. Once you are merging, what decides that a bar shares a point with the growing interval? What happens to its start and end?
7. When a bar starts after the merged end, why can every later bar be copied without a check?
8. Show `three-parts`, then step through it. At each step, ask which of the three parts the bar is in.
9. At the bar that only touches the new interval at an end, does it merge? Which comparison makes sure it does?

## Traps

- **Treating a touch as apart.** Ask whether `[1, 3]` and `[3, 5]` share a point. Let them run `touch-at-start`.
- **Merging only the first overlap.** Ask how many bars the new interval can reach. Let them run `merge-several-middle`.
- **Forgetting the empty list.** Ask what to return when there is nothing to merge with. Let them run `empty-list`.
- **Swallowing everything.** Ask what happens when the new interval covers every bar. Let them run `swallow-all`.

## Prerequisites

- A walk over a list with an index that only moves forward.
- When two closed intervals share a point: each starts at or before the other's end.
