## Pattern

Sort the intervals by start, then sweep through them with an active list of the ones still running.

## Key insight

In start order, every earlier interval has already started, so one question settles the pair: is it still running? One that has ended can't overlap anything later either, so it leaves the list for good.

## Questions that lead there

1. Show `question`. When do two intervals overlap, in terms of their starts and ends? What if one ends just as the other starts?
2. How would you find every pair with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 2,000 intervals? Does it get any cheaper when nothing overlaps?
4. Show `one-question` with the blue interval alone. Stand where it starts. What do you need to know about an interval that started earlier?
5. Now show those that start before it. Which one overlaps it, and which one doesn't?
6. Now show those that start after it. Can any of them overlap the red one? So what can we do with it?
7. In what order should we take the intervals so that we always stand at a start?
8. Show `sweep`, then step through it. Before each step, ask: which intervals on the list have ended, and which pairs do we record?
9. Which cells of the grid stayed blank, and why was it safe never to ask about them?
10. Each one we ask about is either dropped or paired. What does that say about the total work?

## Traps

- **Counting a touch as an overlap.** Ask: "How long do they share if one ends at 3 and the other starts at 3?" Let them run `touching-ends`, then show the picture that keeps the touching interval.
- **Comparing neighbours only.** Ask: "What if one interval is much longer than the rest?" Let them run `example-2`.
- **Dropping only from the front of the list.** Ask: "The list is in start order. Is it also in the order they end?" Let them run `example-4`, where interval 2 ends while interval 1, in front of it, is still running.
- **Answering with positions in the sorted order, or the larger index first.** Ask: "Which list do the numbers in a pair refer to?" Let them run `unsorted-nest`.

## Prerequisites

- Sorting a list of indices by a value each one points to.
- Filtering a list while walking through another one.
