You are given two lists of integers, `a` and `b`, each written in blocks. A block `[value, count]` stands for `count` entries in a row that all hold `value`. Written out in full, or **unrolled**, the two lists have the same number of entries.

Multiply the unrolled lists entry by entry: the first of `a` by the first of `b`, the second by the second, and so on. Return the products in order, written in blocks of the same kind.

The picture shows the first example.

<figure data-figure="question"></figure>

Two neighbouring blocks in the answer must never have the same value. If they would, make them one block with the counts added.

## Constraints

- `1 <= len(a), len(b) <= 10^5`
- `-10^4 <= value <= 10^4` and `1 <= count <= 10^4` in every input block
- Unrolled, `a` and `b` have the same number of entries, at most `10^9`.
- Neighbouring blocks in an input may have the same value.
