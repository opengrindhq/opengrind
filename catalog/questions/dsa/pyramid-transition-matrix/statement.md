You are building a pyramid from coloured blocks. A letter stands for each block's colour. Every row has one block fewer than the row below it, and each block sits on two neighbouring blocks of that row.

You are given the bottom row as a string, `bottom`, and a list of patterns, `allowed`. A pattern `XYZ` lets a block `Z` sit on two neighbours with `X` on the left and `Y` on the right. The order matters: when `X` and `Y` differ, `XYZ` doesn't let anything sit on `Y` then `X`.

<figure data-figure="question"></figure>

Every block above the bottom row must follow one of the patterns. A pattern may be used as many times as you need. Two patterns can start with the same pair, and then either block may go on top.

Return `true` if the pyramid can be built up to a single top block, and `false` otherwise.

## Constraints

- `2 <= bottom.length <= 6`
- `0 <= allowed.length <= 216`
- Each `allowed[i]` has exactly three letters.
- Every letter is one of `A` to `F`.
- All the strings in `allowed` are different.
