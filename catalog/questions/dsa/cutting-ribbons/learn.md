## Pattern

You want the largest size that a whole collection can still be split into. The sizes that work form one block, so you can search for where the block ends.

## Key insight

Counting pieces for one length is quick. Every shorter length gives at least as many pieces, so once a length works, every length below it works too. That monotone pattern lets you narrow the answer by halving.

## Questions that lead there

1. For one length, how many pieces does a single ribbon give, and how do you total them over all ribbons?
2. If a length gives enough pieces, what can you say about a shorter length?
3. So which lengths can be the answer, and which way does a test move the range?
4. How many tests does it take to pin down the answer, if each test halves the range?
5. What should the search return when even the shortest length fails?

## Traps

- **Counting ribbons, not pieces.** Ask whether one long ribbon can give more than one piece. Let them run `equal-ribbons`.
- **Returning one when nothing works.** Ask what the answer should be when the pieces never reach k. Let them run `impossible-large-k`.

## Prerequisites

- Integer division and remainders, to count pieces from a ribbon.
- Binary search over a range of whole numbers, including how to pick the middle without losing the top.
