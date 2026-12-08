## Pattern

A fixed-size window moves around the ring, and each position is tested by looking at the neighbours inside it.

## Key insight

A group of `k` tiles alternates exactly when its last `k - 1` neighbour pairs all differ. So track how long the current unbroken stretch of differing pairs is, instead of testing each window from scratch.

## Questions that lead there

1. How many neighbour pairs does one group contain?
2. A group starting on tile 3 and one starting on tile 4 share most of their pairs. Which ones differ?
3. What happens to a group when one of its pairs matches?
4. How long must the unbroken stretch be before a group ending at the current tile counts?
5. How can the walk include the groups that cross the seam between the last tile and the first?

## Traps

- **Treating the ring as a line.** Ask what happens to a group that starts on the last tile. Let them run `wrap-trap`.
- **One pair short.** Ask how many pairs a group of k tiles has. Let them run `defect-pair`.
- **Equal neighbours.** Ask what a repeated colour does to the stretch. Let them run `all-blue`.

## Prerequisites

- Arrays and index arithmetic that wraps around.
- Counting in one pass with a value that resets.
