## Pattern

Generate every combination by deciding one position at a time, from left to right, and recursing on the rest.

## Key insight

Each question mark is an independent two-way choice, so the answers form a tree whose depth equals the number of question marks. Walking that tree from left to right, with 0 tried before 1, visits the answers already in sorted order. Put each question mark back after its branch so the next branch starts clean.

## Questions that lead there

1. How many answers can a pattern with two question marks have?
2. If you fill the first question mark with a digit, what is left to decide?
3. If you always try 0 before 1 from the left, which answer comes out first?
4. What should a question mark hold when you come back from a branch?

## Traps

- **Counting in binary with the lowest bit on the left.** Ask which question mark the lowest bit controls, and whether the output still looks sorted. Let them run `two-question-marks`.
- **Leaving a choice in place after its branch.** Ask what the question mark still holds after the first branch returns. Let them run `reuse-trap`.

## Prerequisites

- Recursion, and how a call returns to the caller.
- Seeing a set of independent choices as a tree of decisions.
