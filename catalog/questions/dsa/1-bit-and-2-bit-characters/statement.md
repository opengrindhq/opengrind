A text is stored as a list of bits. Each character in it is one of these:

- the single bit `0`
- two bits, `1` followed by `0` or `1`: `10` or `11`

The characters follow each other with no gaps, starting at the first bit. So there is only one way to split the list into characters.

You are given the list `bits`, which always ends in `0`.

<figure data-figure="question"></figure>

Return `true` if the last character is the single bit `0`. Return `false` if it is a two-bit character.

## Constraints

- `1 <= bits.length <= 1000`
- `bits[i]` is `0` or `1`
- The last element of `bits` is `0`
