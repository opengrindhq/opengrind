## Pattern

Cut a region into parts that cover it exactly, skip the empty parts with one question each, and recurse into the rest.

## Key insight

A rectangle with no ships costs one question and settles everything inside it. A rectangle with ships splits into four smaller rectangles that cover it exactly. With at most 10 ships, most parts are empty at every depth, so the number of questions stays small. The cut must leave no gap and no overlap, so each ship is counted once.

## Questions that lead there

1. What does one answer tell you about a whole rectangle at once?
2. How can a rectangle be split so the parts cover it exactly, with no point in two parts?
3. Where do the cut lines go, and which part does a point on a cut line belong to?
4. Roughly how many questions does the search make for 10 ships on a grid 1000 points wide?

## Traps

- **Dropping the cut lines.** Ask which part holds a ship that sits exactly on the middle column. Let them run `midline-ship`.
- **Asking about every point.** Ask how many questions a scan needs to cover a rectangle with a million points. Let them run `empty-plane`.
- **Forgetting the empty part.** Ask what the code should return when a part has no room, such as a single column with no width to split. Let them run `one-column`.

## Prerequisites

- Recursion that splits a range in halves.
- Counting points on an axis, and treating corners as included.
