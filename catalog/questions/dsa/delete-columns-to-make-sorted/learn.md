## Pattern

Scan a grid one column at a time and count the columns that break a simple order rule.

## Key insight

A column is in order only if no letter drops below the letter above it. One drop is enough to rule the column out, so the rest of that column can be skipped.

## Questions that lead there

1. How would you tell, for one column, that it is out of order?
2. Does the whole column need reading, or can one place settle it?
3. Does a pair of equal letters break the order?
4. How many passes over a column does a single check need?

## Traps

- **Comparing only the top and bottom letters.** Ask: "Can a column start low, dip, and end high?" Let them run `dip-in-middle`.
- **Treating equal letters as out of order.** Ask whether a column of repeated letters is in order. Let them run `repeated`.

## Prerequisites

- Comparing letters by their place in the alphabet.
- Two nested loops over a grid.
