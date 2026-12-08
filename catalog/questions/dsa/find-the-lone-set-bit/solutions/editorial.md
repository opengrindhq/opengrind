## Test for one set bit, then read its position

Write `n` in binary and look for a single one. Two facts do the work. First, zero has no ones at all, so it is handled on its own and returned as -1. Second, for any `n` above zero, clearing the lowest set bit leaves zero only when no other bit was set. Subtracting one flips the lowest set bit and the zeros below it, so the bitwise AND removes exactly that bit. If the result is zero, there was exactly one set bit, and its position counted from the lowest bit is the bit length of `n`. Otherwise, return -1.

Walk through three inputs.

- `n = 32`, which is 100000 in binary. `32 - 1` is 31, which is 011111. `32 & 31` is 0, so there is exactly one set bit. Its bit length is 6. Return 6.
- `n = 40`, which is 101000. `40 - 1` is 39, which is 100111. `40 & 39` is 32, not 0, so there is more than one set bit. Return -1.
- `n = 6`, which is 110. `6 - 1` is 5, which is 101. `6 & 5` is 4, not 0. Return -1.

Time: O(1), since the input has at most 30 bits. Space: O(1).
