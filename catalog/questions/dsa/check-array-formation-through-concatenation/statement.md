You get `arr`, a list of distinct whole numbers, and `pieces`, a list of lists. Every piece holds at least one number, and no number appears in more than one place across all the pieces.

Join every piece end to end, using each piece exactly once, in whatever order you like. The numbers inside each piece must stay in their own order. Return `true` if some order makes the joined result exactly `arr`, and `false` otherwise.

## Constraints

- `1 <= pieces.length <= arr.length <= 100`
- The lengths of the pieces add up to `arr.length`.
- `1 <= pieces[i].length <= arr.length`
- `1 <= arr[i], pieces[i][j] <= 100`
- The numbers in `arr` are distinct.
- The numbers across `pieces` are all distinct.
