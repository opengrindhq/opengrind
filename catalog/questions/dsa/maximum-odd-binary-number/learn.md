## Pattern

Fix the one bit that the rule forces, then fill the rest as large as possible.

## Key insight

A number is odd when its last bit is 1. So one 1 is pinned to the end. Every other bit should be as far left as it can go, which means 1s first and 0s after them.

## Questions that lead there

1. Which bit decides whether a binary number is odd?
2. If you must use one 1 there, what are you left with?
3. Among the remaining bits, which order gives the largest number?
4. Does the order of the original string matter for the answer?
5. Can you describe the whole answer using only two counts?

## Traps

- **Keeping the original order.** Ask: "Where do the zeros end up if you only move one 1?" Let them run `trap-keep-order`.
- **Sorting everything.** Ask: "What is the last bit of your result?" Let them run `trap-sorted-desc`.

## Prerequisites

- Reading a binary number from left to right.
- Knowing that a binary number is odd exactly when its last bit is 1.
