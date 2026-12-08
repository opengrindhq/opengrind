## Pattern

Repeatedly take the best available pair, where a pair is best when it is the closest, and remove both members from play.

## Key insight

The whole process is a single walk over all pairs in order of distance. Each pair is either taken, or skipped because one member is already used. Distances are small, so the order can come from groups rather than a full sort.

## Questions that lead there

1. What is the closest pair on the whole campus? Which worker and bike does it use up?
2. After that pair is taken, what changes for the other pairs?
3. Could you list every pair with its distance, and take them from the closest?
4. Why does the tie rule matter, and where could it be written into the order?
5. Distances are at most 1998. What does that let you do instead of a full sort?

## Traps

- **Worker by worker.** Ask whether an early worker could take a bike that a later worker is closer to. Let them run `greedy-by-worker`.
- **Straight-line distance.** Ask which measure the statement uses. Let them run `euclid-trap`.
- **Ties.** Ask what the rule says when two pairs are equally close. Let them run `small-cluster`.

## Prerequisites

- Lists of pairs, and sorting them by a key.
- Manhattan distance, and why it is the sum of two absolute differences.
