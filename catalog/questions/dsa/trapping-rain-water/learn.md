## Pattern

The water over each position depends on the tallest wall on each side; compute those maxima once, or walk in from both ends so only the smaller side matters.

## Key insight

Water above a column rises to the lower of the tallest column on its left and the tallest on its right. When walking in from both ends, the side with the shorter current column already knows its level: the other side has a wall at least as tall.

## Questions that lead there

1. Look at one column. What decides how high the water above it rises?
2. Write that as a formula. What does it cost to compute for every column?
3. The brute force rescans the same columns. What could you compute once from each end?
4. Do you need both maxima exactly, or only the smaller one?
5. Walking in from both ends, when do you know the smaller one for sure?

## Traps

- **Filling between neighbouring peaks.** A small peak inside a big basin doesn't hold the level down. Let them run `wa-neighbouring-peaks`.
- **Only the running maximum from the left.** Water runs off where the row falls to the right. Let them run `wa-left-running-max`.
- **Filling everything to the tallest column.** Let them run `wa-fill-to-tallest`.
- **One level per side of the tallest column.** Let them run `wa-one-level-per-side`.
- **Negative water.** A column taller than both sides holds nothing, not a negative amount.

## Prerequisites

- Prefix maxima: the tallest so far, built in one pass.
- Two pointers moving inward.
