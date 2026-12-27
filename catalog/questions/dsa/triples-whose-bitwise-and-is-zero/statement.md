Given a list of integers `nums`, count the triples of positions `(i, j, k)` where the bitwise AND of `nums[i]`, `nums[j]` and `nums[k]` is 0.

The AND of three numbers has a 1 in a binary place only when all three numbers have a 1 there. So it is 0 when no place has a 1 in all three.

A position can be used more than once in a triple, and order matters: `(0, 0, 1)` and `(0, 1, 0)` are two different triples. Values can repeat, and each position counts separately.

Return the number of triples, or 0 if there are none.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 1000`
- `0 <= nums[i] < 2^16`
