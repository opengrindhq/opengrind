## Pattern

Count per row and per column first, then read each pixel against those counts.

## Key insight

A pixel's lonely status depends only on how many black pixels share its row and how many share its column. Counting those once makes each check two lookups, instead of a scan.

## Questions that lead there

1. For one black pixel, what decides whether it is lonely?
2. What does checking only the row miss?
3. If you know how many black pixels each row holds, what does that tell you about one pixel in it?
4. How many scans do you make for each black pixel in the direct method, and how long is each one?
5. Can a pixel be alone in its row and still not be lonely? What does that mean for the rule you apply?

## Traps

- **Checking only the row.** Ask: "Can another black pixel sit in this pixel's column?" Let them run `lonely-trap`.
- **Accepting either check.** Ask: "A pixel is alone in its row but shares its column. Is it lonely?" Let them run `tall-column`.

## Prerequisites

- Two-dimensional grids and nested loops.
- Counting with arrays indexed by row or column.
