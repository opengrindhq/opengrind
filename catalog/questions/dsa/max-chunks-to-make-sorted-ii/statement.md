You get a list `arr` of whole numbers. The same value can appear more than once.

Cut `arr` into pieces of neighbouring items. Each piece has at least one value, and one piece holding the whole list is allowed. Then sort each piece on its own and join the pieces in their original order. The result must be the whole list in sorted order, smallest first.

Return the largest number of pieces you can cut `arr` into.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 2000`
- `0 <= arr[i] <= 10^8`
