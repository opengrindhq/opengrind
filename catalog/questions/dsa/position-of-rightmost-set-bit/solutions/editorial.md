## Count from the right

Walk the bits from the least significant end. If the lowest bit is 0, shift the number right and add 1 to the position. Stop at the first 1. Since n is at most 10^9, it has at most 30 bits, so the loop runs at most 30 times: O(log n) time, O(1) space.

## Isolate the rightmost set bit

The expression `n & -n` keeps only the rightmost set bit. Below that bit, n and -n are both zero. At that bit, both are 1. Above it, n and -n are opposite, so the AND gives 0 there. The result is a power of two, and its bit length is the position we want.

So the answer is the bit length of `n & -n`. It takes a fixed number of operations on a fixed-width integer: O(1) time, O(1) space.

On the first example, `n = 12`:

| Method | Working | Result |
|---|---|---|
| Shift | 1100, low bit 0, shift to 110 (position 2); low bit 0, shift to 11 (position 3); low bit 1, stop | 3 |
| Isolate | 12 is 01100 and -12 is 10100; AND is 00100 = 4; bit length of 4 is 3 | 3 |

Both methods agree. The shift loop is simple and fast enough here. The isolate method is the one to give in an interview, because it shows you can reason about how negation changes the bits.

When n is a power of two, the answer is the position of its single set bit, so the same formula still works.
