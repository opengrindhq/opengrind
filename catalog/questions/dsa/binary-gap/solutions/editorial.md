## Scan the bits from the bottom

Write n in binary and walk its digits from the lowest bit up. Keep two things: the position of the last 1 bit you passed, and the widest distance found so far.

When you reach a 1 bit and there was a 1 bit before it, the distance between them is the current position minus the remembered one. Keep the larger of that and the widest so far. Then remember the current position as the new last 1.

Zeros need no handling. They just move the position forward, so the distance counts them without any extra work.

Take n = 35, which is 100011 in binary. Positions 0, 1 and 5 hold 1 bits.

| Position | Bit | Last 1 before | Gap | Widest |
|---|---|---|---|---|
| 0 | 1 | none | - | 0 |
| 1 | 1 | 0 | 1 | 1 |
| 2 | 0 | 1 | - | 1 |
| 3 | 0 | 1 | - | 1 |
| 4 | 0 | 1 | - | 1 |
| 5 | 1 | 1 | 4 | 4 |

The answer is 4.

This takes one step per bit of n, which is at most 30 bits for 10^9: O(log n) time and O(1) space. The brute force that compares every pair of 1 bits is also fast here, but the scan is just as short and needs no list.
