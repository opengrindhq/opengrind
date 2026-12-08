## Pattern

Counting in blocks. A position in a sorted list of arrangements tells you each digit directly, once you know how big each block is.

## Key insight

Arrangements that start with the same digit sit together, and every block has the same size. Dividing the position by the block size gives the index of the first digit. The remainder is the position inside that block, and the same rule picks the rest.

## Questions that lead there

1. How many arrangements are there for 9 digits? Do you need to write all of them down to find one?
2. Take 3 digits. How many arrangements start with 1? With 2? With 3?
3. If you know which block the position is in, how many positions come before it?
4. Does the same reasoning apply to the digits after the first one? What is left?
5. Which number tells you the block size when m digits are left?
6. What would the division give you if the position were zero?

## Traps

- **Off by one on the position.** Ask whether position 1 should be index 0 or index 1. Let them run `one-digit`.
- **Listing the arrangements in swap order.** Ask whether the listing comes out sorted. Let them run `last-of-three`.
- **Wrong block size.** Ask how many arrangements share a first digit when two digits are left. Let them run `last-of-six`.

## Prerequisites

- Integer division and remainders.
- Factorials, and why n! counts the arrangements of n digits.
- Removing an item from a list by its index.
