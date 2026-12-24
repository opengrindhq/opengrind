## Pattern

Repeatedly match the best free pair. Fix the order of all the pairs once, then walk it, skipping pairs that are used up.

## Key insight

Handing out a bike never changes a distance. So one order of the pairs, closest first, is right for the whole run. Distances are small whole numbers, so that order comes from columns, one per distance, with no sorting.

## Questions that lead there

1. Show `question`. Which worker and bike are matched first, and how far apart are they?
2. What if each worker just took its nearest free bike, in list order? Show `worker-by-worker`, then step through it.
3. Which match in that picture broke the rule?
4. How would you follow the rule exactly, with no cleverness? How many pairs do you measure for 1,000 workers and 1,000 bikes?
5. After a bike is handed out, which distances change? So what can you work out once and keep?
6. You reach a pair whose bike is already taken. Could you ever need that pair later?
7. Distances are whole numbers of at most 1998. How could you put the pairs in order without comparing them? Show `line-up`, then step through it.
8. Two pairs land in the same column. Which one is on top, and why is that the tie rule?
9. Now how do you hand out the bikes? Show `walk`, then step through it.
10. When can you stop reading?

## Traps

- **Worker by worker.** Ask whether an early worker could take a bike that a later worker is closer to. Let them run `greedy-by-worker`.
- **Straight-line distance.** Ask which distance the statement uses. Let them run `euclid-trap`.
- **The later worker wins a tie.** Ask who gets a bike that two workers are equally close to. Let them run `example-3`.
- **The later bike wins a tie.** Ask which bike a worker gets when two are equally close. Let them run `small-cluster`.
- **Checking only the bike.** Ask what happens when a worker who has a bike comes up again. Let them run `example-1`.

## Prerequisites

- Lists of lists, and nested loops over two lists.
- Manhattan distance: the difference in x plus the difference in y.
