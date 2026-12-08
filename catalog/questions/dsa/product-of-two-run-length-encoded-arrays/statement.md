Each input is a sequence of blocks. A block `[value, count]` means `count` consecutive entries that all hold `value`. Unrolling both sequences gives two lists of identical size.

Return a list of `[value, count]` blocks, built so that its entries are the pairwise multiplications of those two unrolled lists, in order. Whenever two adjacent blocks in your output carry the same value, fuse them into a single block, so no two neighbouring blocks in the answer share a value.

## Constraints

- `1 <= len(a) <= 10^5`
- `1 <= len(b) <= 10^5`
- Each block is `[value, count]` with `-10^4 <= value <= 10^4` and `1 <= count <= 10^4`
- Unrolled, `a` and `b` have the same number of entries, at most `10^9`
- Neighbouring blocks in an input may have the same value
