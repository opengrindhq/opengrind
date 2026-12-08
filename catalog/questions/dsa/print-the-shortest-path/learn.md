## Pattern

Settle the nearest unfinished point first, then push outward from it. Keep a way back from each point so the route can be printed.

## Key insight

Every road adds time, so once the nearest town is popped, no later road can make it any nearer. Its distance is final. Each town popped in turn is final in the same way, so one pass over the roads, in order of distance, gets every answer.

## Questions that lead there

1. Write the version that relaxes every road `n - 1` times out loud. How many steps is it for 10,000 towns?
2. Which town can you be sure of first? Why can't a later road beat it?
3. After that town is settled, which towns' best values might change?
4. What structure gives you the nearest unsettled town quickly?
5. A town can be pushed more than once. How do you spot an out-of-date entry?
6. How do you print the route when you only know the total?

## Traps

- **Fewest roads.** Ask whether the route with the fewest roads is always the quickest. Let them run `fewest-roads-not-quickest`.
- **One-way reading.** Ask whether a road can be driven against the way it is written. Let them run `roads-listed-backwards`.
- **Parallel roads.** When two roads join the same towns, only the quicker one counts. Let them run `parallel-roads`.

## Prerequisites

- Graphs as adjacency lists, and a breadth-first search.
- Heaps: push and pop the smallest item.
- Why a greedy choice is safe when all weights are positive.
