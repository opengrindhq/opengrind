## Pattern

Sort by one edge, then make a single pass that keeps the group currently being built.

## Key insight

After sorting by start, every interval that could overlap the group being built comes next, and no earlier one can reach it. So only the end of that group matters. A new interval joins if its start is at or before that end, and then the group's end becomes the larger of the two ends.

## Questions that lead there

1. How would you check every pair? Why does merging make that awkward?
2. If the intervals were in order of their starts, which ones could overlap the one you are building?
3. What single number tells you whether the next interval joins?
4. Two intervals share only the point 5. Do they overlap by the rule in the statement?
5. When one interval sits inside another, which end must the combined interval keep?
6. Why is sorting by end not enough by itself?

## Traps

- **Treating touching intervals as apart.** The rule says touching counts as overlap. Let them run `touch-at-a-point`.
- **Shrinking the end.** A short interval inside a long one must not cut the group's end. Let them run `nested-inside`.
- **Joining neighbouring whole numbers.** Ask whether [1, 2] and [3, 4] share a point. Let them run `neighbouring-whole-numbers`.
- **Sorting by the wrong edge.** Sorting by end lets a later-starting interval swallow an earlier group. Let them run `inner-starts-later`.

## Prerequisites

- Sorting a list of pairs, and comparing pairs in order.
- Keeping one running value through a single pass.
