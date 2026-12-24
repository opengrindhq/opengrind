Dominoes stand side by side in a row. Domino `i` shows `tops[i]` on its top half and `bottoms[i]` on its bottom half. Each is a number from 1 to 6.

<figure data-figure="question"></figure>

A turn takes one domino and swaps its top and bottom numbers. The dominoes stay in their places.

Return the fewest turns after which every top half shows the same number, or every bottom half shows the same number. If one row already does, return 0. If no turns can do it, return -1.

## Constraints

- `2 <= tops.length <= 2 * 10^4`
- `bottoms.length == tops.length`
- `1 <= tops[i], bottoms[i] <= 6`
