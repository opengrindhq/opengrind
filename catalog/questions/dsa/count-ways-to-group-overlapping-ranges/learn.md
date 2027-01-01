## Pattern

Sort by start, then one walk that counts where a new cluster begins. Each cluster doubles the count.

## Key insight

Ranges linked by shared whole numbers, directly or through a chain, move as one cluster, and each cluster freely picks one of two groups. Sorted by start, a range that starts past the largest end so far begins a new cluster, because no later range can reach back.

## Questions that lead there

1. Show `question`. Which bars must go in the same group, and which are free?
2. If one range shares a number with two others, can those two be in different groups?
3. How would you find everything that must stay together, starting from one range? Show `spread`, then step through it. Before a step, ask: which ranges does this one bring in?
4. Show `choices` up to the blue cluster. How many choices does a whole cluster have?
5. Does the blue cluster's choice limit the orange one? Show the orange cluster, then the purple one. What does each new cluster do to the count?
6. Look back at the grid of checks in `spread`. How many checks is that for 100,000 ranges?
7. Do we need to know who is in each cluster, or only how many there are?
8. If we meet the bars from left to right, when do we know a cluster is complete?
9. Which one number do we have to remember to tell? Show `walk`, then step through it. Before each step, ask: does this bar join, or start a new cluster?
10. At the bar that ends inside the cluster, should the red line move back?

## Traps

- **Keeping the latest end.** A short range inside a long one must not pull the red line back. Let them run `nested-cluster`.
- **Joining ranges that only touch.** Ask whether 1 to 3 and 4 to 6 have a whole number in common. Let them run `touching-pair`.
- **Walking the list in the order given.** Without the sort, a range can start before ranges already met. Let them run `three-spaced-shuffled`.
- **Counting links instead of clusters.** Five ranges in a chain have four links but make one cluster. Let them run `chain-of-five`.

## Prerequisites

- Sorting a list of pairs by their first value.
- One pass over a list that keeps a running largest value.
- Independent choices multiply: two ways and then two ways make four.
