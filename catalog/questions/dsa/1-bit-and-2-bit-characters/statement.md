Text is stored in bits. A character is encoded either as a single `0`, or as a `1` followed by one more bit, which makes `10` or `11`. Characters follow one another with no gaps, and every bit belongs to exactly one character.

You are given a list `bits` that describes a text. Decode it from the left, and return `true` if its final character must be the single-bit character `0`, or `false` if the final character is the second half of a two-bit character.

## Constraints

- `1 <= bits.length <= 1000`
- `bits[i]` is `0` or `1`
- The last element of `bits` is `0`
