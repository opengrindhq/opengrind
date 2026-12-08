## Pattern

Count pairs of cut points where two monotone rules hold, using running totals and a search for the block of valid cuts.

## Key insight

Once the left cut is fixed, the valid middle cuts form one block. The first rule only gets easier as the middle cut moves right, and the second only gets harder. So the block's size is a difference of two positions.

## Questions that lead there

1. How many pairs of cut points does the brute force check for 100,000 numbers?
2. How do you find any piece's sum without adding it up again?
3. For a fixed left cut, what happens to the middle piece as the middle cut moves right? What about the right piece?
4. So where do the valid middle cuts start, and where do they stop?
5. Can you count them without listing them?

## Traps

- **Strict comparisons.** Ask whether equal sums are allowed by the rule. Let them run `tie-pieces`.
- **Only one side checked.** Ask what the right piece has to do. Let them run `heavy-middle`.
- **Counting one cut per left piece.** Ask whether one left cut can have several good middle cuts. Let them run `zeros-four`.

## Prerequisites

- Running totals over an array.
- Binary search on a sorted array, including finding the first and last position of a range.
