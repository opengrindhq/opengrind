## Pattern

A sliding window of fixed size on a ring, replaced by one number: the run of alternating tiles that ends here.

## Key insight

A group of `k` tiles alternates exactly when the run at its last tile is at least `k`. The next tile adds one new pair, so the run is updated with one comparison.

## Questions that lead there

1. Show `question`. How many groups are there on this ring, and which of them wrap?
2. How would you count the ones that alternate with no cleverness at all? Show `every-group`, then step through it.
3. How many pairs does a group of 4 tiles have? How does the code find the tiles after the last one?
4. Look at the crosses in the grid. How many different matches are there, and how often was each one met?
5. How many comparisons is that for 100,000 tiles that all alternate, in groups of 50,000?
6. A group starting on tile 3 and one starting on tile 4 share most of their pairs. Which pair is new?
7. You stand on a tile and know how many tiles in a row, up to here, alternate. What can you say about the group that ends here?
8. What happens to that number when the next tile differs? And when it matches? Show `one-walk`, then step through it.
9. Where must the walk stop, so that every group that wraps is finished?
10. What if no two neighbours match anywhere? Show `no-break`, then step through it. Why "at least `k`" and not "exactly `k`"?
11. What if the code never let a group wrap? Show `never-wraps`, then step through it.
12. What if it compared one pair too few in each group? Show `one-short`, then step through it.

## Traps

- **Reading the tiles as a line.** Ask: "Can a group start on the last tile?" Let them run `wrap-trap`.
- **Comparing one pair too few.** Ask how many pairs a group of 3 tiles has. Let them run `defect-pair`.
- **Starting the run again at 0.** The tile that matched is itself a run of 1. Let them run `example-1`.
- **Counting only when the run is exactly k.** A longer run ends a new group at every tile. Let them run `example-2`.

## Prerequisites

- Arrays and a single pass over them.
- The remainder operator, to come back to tile 0 after the last tile.
