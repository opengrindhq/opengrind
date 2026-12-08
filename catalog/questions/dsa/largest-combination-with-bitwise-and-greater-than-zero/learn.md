## Pattern

Look at one bit at a time. A group whose AND is above 0 must share at least one bit.

## Key insight

The AND of a group keeps exactly the bits that every member has. So its AND is above 0 when, and only when, the group shares some bit. The biggest such group is the biggest set of numbers that all have one common bit, and each bit can be counted on its own.

## Questions that lead there

1. For a group's AND to be above 0, what has to be true of at least one bit?
2. If you pick the bit that a group shares, which candidates can be in that group?
3. How many bit positions do you need to check, given the largest value?
4. Does the order of the candidates change the answer?
5. What would you do with the counts for each bit?
6. Could a greedy walk through the list, keeping each candidate that fits, ever miss the best group?

## Traps

- **Walking the list in order.** Ask whether an early pick can block a bigger group. Let them run `greedy-trap`.
- **Stopping at the low bits.** Ask which bit is the highest a value can have. Let them run `high-bit-trap`.
- **Repeated values.** Ask whether two equal values count as two entries. Let them run `same-six`.

## Prerequisites

- Bitwise AND, and testing whether a bit is set.
- Counting with an array.
