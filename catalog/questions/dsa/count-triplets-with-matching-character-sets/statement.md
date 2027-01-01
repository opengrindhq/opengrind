You are given a string `s` of lowercase English letters. A triple `(i, j, k)` with `i <= j < k` picks two pieces of `s` that touch:

- the left piece, from position `i` to position `j`
- the right piece, from position `j + 1` to position `k`

Positions start at 0, and a piece includes both of its ends.

<figure data-figure="question"></figure>

A triple counts when both pieces use exactly the same set of letters. Order and repeats don't matter: `ab` and `bba` use the same set.

Return the number of triples that count. It can be larger than a 32-bit integer, and it is 0 when no triple counts.

## Constraints

- `2 <= s.length <= 5000`
- `s` contains only lowercase English letters
