You get `arr`, a list of distinct integers, and `pieces`, a list of lists of integers. No number appears twice in `pieces`, whether in one piece or in two.

Put the pieces in any order you like and join them end to end. Use every piece exactly once, and keep the numbers inside each piece in their own order. Return `true` if some order gives exactly `arr`, and `false` otherwise.

`pieces` may hold numbers that are not in `arr`. The answer is then `false`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= pieces.length <= arr.length <= 100`
- `1 <= pieces[i].length <= arr.length`
- The lengths of the pieces add up to `arr.length`.
- `1 <= arr[i], pieces[i][j] <= 100`
