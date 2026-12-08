A row of dominoes lies in order. Domino `i` shows `tops[i]` on its top half and `bottoms[i]` on its bottom half, each a number from 1 to 6. You may turn any domino over, which swaps its top and bottom numbers.

Turn as few dominoes as possible so that every top half shows the same number, or every bottom half shows the same number. Return that number of turns. If no turns can do it, return -1.

## Constraints

- `2 <= tops.length <= 2 * 10^4`
- `bottoms.length == tops.length`
- `1 <= tops[i], bottoms[i] <= 6`
