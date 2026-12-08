## Pattern

Pass a quantity down a triangle, where each cell keeps what it can and sends the rest to the cells below.

## Key insight

A glass keeps at most one cup, and what it cannot keep splits evenly to the two glasses below. Once you know the inflow to every glass in one row, the next row's inflows follow directly, so the answer is found row by row.

## Questions that lead there

1. If one cup goes in the top glass, how full does it get? What if two go in?
2. When a glass is full, where does its extra go, and how much?
3. Does a glass in row one pass its extra on to row two as well?
4. If you know the inflow to each glass in a row, how do you get the inflow to the row below?
5. What should you report for a glass that received more than one cup?

## Traps

- **Dropping the spill below row one.** Ask what a full glass in row one does with its extra. Let them run `spill-below-row-one`.
- **Sending all the spill one way.** Ask whether the glass on the right gets anything. Let them run `left-only-trap`.
- **Simulating every cup.** Ask how many cups the limits allow. Let them run `top-large-pour` and see the cup-by-cup version time out.

## Prerequisites

- Two-dimensional lists with rows of growing length.
- Floating-point numbers, and why a small tolerance is used when comparing them.
