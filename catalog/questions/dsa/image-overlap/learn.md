## Pattern

Count how often each relative offset appears between two sets of points.

## Key insight

A slide is only useful if it lines up one black cell from each picture. Each pair of black cells names exactly one slide, so counting the pairs by slide gives every overlap at once.

## Questions that lead there

1. If you pick one black cell in each picture, which slide puts them on top of each other?
2. How many pairs of black cells are there, and how many slides does that give?
3. If many pairs give the same slide, what does that say about the overlap?
4. Does the best slide always move the picture down or to the right?
5. Why would the first black cell of each picture be the pair that lines up?

## Traps

- **Down and right only.** Ask: "Can a slide move the picture up or to the left?" Let them run `up-left-trap`.
- **The first black cells.** Ask: "What if the first black cells are not the ones that line up?" Let them run `first-ones-trap`.

## Prerequisites

- Two-dimensional grids and their coordinates.
- Counting with a map or dictionary.
