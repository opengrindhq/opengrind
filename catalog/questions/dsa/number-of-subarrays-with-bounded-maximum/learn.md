## Pattern

One pass that counts, for each end position, how many start positions still work.

## Key insight

For a piece ending at the current entry, two earlier positions decide whether it counts. The latest entry above the bound rules out every start before it. The latest entry inside the range keeps the starts that still reach an in-range value. Only the starts between those two positions are valid, so each entry adds that count.

## Questions that lead there

1. How many pieces does the brute force check for 100,000 entries?
2. For a piece that ends at one entry, which starts are worth trying?
3. If a piece holds an entry above `right`, can it ever count?
4. Does an entry below `left` ever make a piece count on its own?
5. Suppose the latest entry above `right` sits at position 4 and the latest in-range entry at position 6. Which starts are still valid for a piece ending at position 7?
6. How does that count change as the end moves forward?

## Traps

- **Counting only up to the upper bound.** Ask: "Does a piece whose largest value is 1 belong when left is 2?" Let them run `upper-bound-trap`.
- **Cutting the list at every entry outside the range.** Ask whether a small entry can sit inside a valid piece. Let them run `run-trap`.
- **A bound of zero.** Zero is a legal value, and the huge entry in the middle can't help a piece. Ask: "With both bounds 0 in 0, 1000000000, 0, does the big entry stop the lone zeros from counting?" Let them run `zero-value-band`.

## Prerequisites

- Subarrays and running maximums.
- Counting the pieces that end at each position.
