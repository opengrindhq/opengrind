## Pattern

Try every subset, and run all-pairs shortest paths (Floyd-Warshall) on each one. It fits because there are at most 10 branches, so at most 1,024 sets.

## Key insight

Closing a branch removes every route that stopped there. So each set of open branches needs its own table of distances, where only open branches get a turn as a stop.

## Questions that lead there

1. Show `question`. Close branch 1. How far apart are branches 0 and 2 now, and how far were they before?
2. Each branch is open or closed. How many sets is that for 3 branches, and for 10?
3. Could you measure the distances once and use them for every set? Show `one-map-for-all`, then step through it. At which step is the table wrong?
4. So what must be done again for each set?
5. Take one set. Before any stops are allowed, what goes in the table for two branches with a road, with two roads, and with none?
6. Now one open branch gets a turn as a stop. Which two distances do you add for a pair, and when do you write the sum down?
7. Which branches never get a turn?
8. Once the table is finished, how do you decide whether the set counts?
9. Show `every-set`, then step through it. Branches 0 and 2 alone fail. Why does the set with all three pass?
10. How many checks is that for 10 branches?

## Traps

- **Measuring once, on the whole map.** Ask: "Branch 1 is closed. Does your table know that?" Let them run `trap-closed-hub`.
- **Keeping the first of two roads.** Ask: "Two roads join the same pair. Which one do you drive?" Let them run `two-parallel-roads`.
- **No route treated as no distance.** Ask: "What does your table hold for two branches that can't reach each other?" Let them run `example-1`.
- **Skipping bigger sets after a small one fails.** Ask: "Can opening one more branch bring two others closer?" Let them run `example-2`.
- **The stop in the innermost loop.** Ask: "When you settle this pair, do you already know both parts of the route?" Let them run `six-ring-loose`.
- **Forgetting that everything may close.** Ask: "Is there any pair to check when no branch is open?" Let them run `single-branch`.

## Prerequisites

- Graphs as a list of roads, with a length on each road.
- A two-dimensional list as a table of distances.
- Reading the bits of a number with a shift and an "and".
