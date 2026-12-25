Players stand in one row for a photo. They should stand from shortest to tallest, but some are in the wrong place.

You are given `heights`, the row as it stands now: `heights[i]` is the height of the player at place `i`. The correct row holds the same heights, from smallest to largest.

Return the number of places `i` where the height now and the height in the correct row differ. Heights can repeat, and a place is right whenever its height is right, whichever player of that height stands there. If the row is already correct, return 0.

The picture shows the third example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= heights.length <= 100`
- `1 <= heights[i] <= 100`
