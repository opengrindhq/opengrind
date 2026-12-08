## Pattern

Split a sequence into pieces and build the best total for each prefix from the best totals before it.

## Key insight

The best split of the first i elements ends with one last piece. Whatever comes before that piece is itself the best split of an earlier prefix. So each answer is built from answers already found, and the last piece only has to try lengths from 1 to k.

## Questions that lead there

1. What does the last piece of a split of the first i elements look like?
2. For each length of that piece, what else must be in the total?
3. If you knew the best total for every shorter prefix, how many choices would the last piece have?
4. As the last piece grows one element to the left, what needs to be tracked to get its value?
5. Why is cutting full blocks from the left not always best?
6. In what order must the prefix totals be filled in?

## Traps

- **Cutting fixed blocks.** Ask whether a shorter piece in the middle could give a bigger total. Let them run `fixed-blocks-trap`.
- **Pieces shorter than k only.** Ask whether a piece of exactly k elements is ever allowed, and what it gains. Let them run `pair-beats-singles`.
- **Zeros inside a piece.** Ask what a piece becomes when zeros sit beside a large value. Let them run `zero-around-nines`.

## Prerequisites

- Arrays and consecutive pieces of an array.
- Building a table from smaller inputs, one entry at a time.
- Running maximum: carrying the largest value seen so far as a range grows.
