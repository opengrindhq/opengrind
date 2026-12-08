Blocks are stacked into a pyramid. Each block has a colour, given by one letter. Every row has one block fewer than the row beneath it, and each block sits on the two neighbouring blocks below it.

A pattern is a three-letter string `XYZ`. It says that block `Z` sits on a left block `X` and a right block `Y`. Only the patterns in `allowed` may be used. The order matters, so `XYZ` and `YXZ` are different patterns.

You are given the bottom row, `bottom`. Return `true` if the pyramid can be built up to a single top block, with every pattern used in `allowed`, and `false` otherwise.

## Constraints

- `2 <= bottom.length <= 6`
- `0 <= allowed.length <= 216`
- Each `allowed[i]` has exactly three letters
- Every letter is one of `A` to `F`
- All the strings in `allowed` are different
