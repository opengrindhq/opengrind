## Pattern

Checking each index against the indices right next to it, with no need to look further away.

## Key insight

A local minimum depends only on its immediate neighbours. Once you compare an index with those neighbours, its answer is settled, so every index can be handled in one pass. The ends have one neighbour, so they face one comparison only.

## Questions that lead there

1. How many neighbours does an inner index have? How many does the first index have?
2. What does strictly less than both neighbours mean when a neighbour ties with the element?
3. If you can see only an index and its neighbours, what can you decide about it?
4. Can you decide every index that way without looking at anything further away?
5. What should the output hold when a row has no entries?

## Traps

- **Skipping the corners.** Ask whether the first index can be a maximum. Let them run `pair-rising`.
- **Ties counting as minima or maxima.** Ask what strictly means here. Let them run `all-equal`.
- **Comparing only with the left side.** Ask what the right neighbour says. Let them run `left-only-trap`.
- **Empty rows.** Ask what the output must show when there are no minima. Let them run `no-minimum`.

## Prerequisites

- Indexing an array, including its first and last positions.
- Comparing values strictly, and knowing what ties do to the comparison.
