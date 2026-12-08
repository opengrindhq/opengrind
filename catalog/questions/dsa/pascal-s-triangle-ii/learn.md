## Pattern

A sequence built one row from the one before it, where each step only needs the last result.

## Key insight

Each entry of a row depends only on values from the row above, so you never need the earlier rows. And the entries of one row are linked: each one follows from the one before it by a simple step.

## Questions that lead there

1. Write the first five rows. Which entries can you get from the row directly above?
2. Do you need every row on the way, or only the one you were asked for?
3. If you update one row in place, which direction keeps the old values you still need?
4. How does one entry in a row relate to the entry before it?

## Traps

- **Updating left to right.** Ask: "When you update an entry, has its left neighbour already changed?" Let them run `row-six`.
- **Building the wrong row.** Ask how many rows the loop must build for row seven, counting from zero. Let them run `row-seven`.
- **Forgetting the top of the range.** Ask what the largest row in range looks like and whether the numbers fit in 32 bits. Let them run `row-thirty-three`.

## Prerequisites

- Lists and building a list in a loop.
- Integer division, and why a quotient can be exact.
