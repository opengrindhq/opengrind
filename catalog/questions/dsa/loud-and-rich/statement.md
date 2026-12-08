Meet `n` people, labelled 0 through `n - 1`. Their wealth levels are all distinct, and so are their quietness levels.

`richer` is a list of pairs `[a, b]`, meaning person `a` is known to be wealthier than person `b`. The pairs are consistent: no chain of them ever leads back to where it started.

`quiet[x]` is the quietness level of person `x`. These levels are the whole numbers from 0 to `n - 1`, each used once, so exactly one person has the lowest value.

For each person `x`, collect every person who is guaranteed to be at least as wealthy as `x`, following the pairs in `richer` through any number of links. Person `x` belongs to their own collection. Name the person in that collection with the lowest quietness level.

Return a list whose entry at position `x` is the name you found for person `x`.

## Constraints

- `n == quiet.length`
- `1 <= n <= 500`
- `quiet` holds each whole number from 0 to `n - 1` exactly once
- `0 <= richer.length <= n * (n - 1) / 2`
- Each pair `[a, b]` has `0 <= a, b < n` and `a != b`
- No pair appears twice in `richer`
- The pairs in `richer` agree with each other
