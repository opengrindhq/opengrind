## Mirror and add the bit

Start with the list `[0]`, which is the only valid list for zero bits. To get the list for one more bit, append the current list in reverse order, with the new bit set on every value. The first half is already valid. The second half is valid too, because reversing it keeps neighbours next to each other, and setting one bit adds the same flip to every pair.

The two halves meet at the last value of the first half and the first value of the second half. Those two values are the same except for the new bit, so they differ in exactly one bit. The wrap-around pair is the top bit alone against 0, which also differs in one bit. Each step doubles the list, so the total time is O(2ⁿ) and the space is O(2ⁿ).

Walkthrough for n = 3:

- Start with `[0]`.
- Add bit 0. Append `[0]` reversed with bit 0 set: `[0, 1]`.
- Add bit 1. Append `[0, 1]` reversed with bit 1 set: `[0, 1, 3, 2]`.
- Add bit 2. Append `[0, 1, 3, 2]` reversed with bit 2 set: `[0, 1, 3, 2, 6, 7, 5, 4]`.

The last value 4 and the first value 0 differ in one bit, so the list is valid.

## Shift and xor

The value at position `i` can be computed directly as `i xor (i >> 1)`. Going from `i` to `i + 1` changes exactly one bit of the result, and the formula is easy to check for every position. This takes O(2ⁿ) time and O(2ⁿ) space for the output.
