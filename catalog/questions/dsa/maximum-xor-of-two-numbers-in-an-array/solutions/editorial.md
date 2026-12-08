## Check every pair

Try every pair of entries, including an entry paired with itself, and keep the largest XOR. This is correct. But with up to 200,000 numbers there are about 2 × 10^10 pairs, so it is O(n²) time and far too slow. The space is O(1).

## Decide the answer one bit at a time, from the top

The answer is built from its highest bit down. For each bit, the question is whether some pair of numbers can have that bit set in the answer, given the bits already chosen above it.

Two numbers XOR to a value whose top bits are the XOR of their top bits. So for a bit position, shift every number right to keep only its bits from that position up. These shortened values are called prefixes. Put them in a set. A candidate answer with the new bit set is possible if two prefixes in the set XOR to the candidate. A set lookup checks that.

Take `nums = [6, 9, 12]`. The best XOR is 15. Every number is below 16, so the bits above bit 3 are all 0 and leave the answer at 0; the table starts at bit 3.

| Bit | Prefixes (number shifted right) | Answer so far |
|---|---|---|
| 3 | 0, 1, 1 | 1 (0 XOR 1 = 1) |
| 2 | 1, 2, 3 | 3 (1 XOR 2 = 3) |
| 1 | 3, 4, 6 | 7 (3 XOR 4 = 7) |
| 0 | 6, 9, 12 | 15 (6 XOR 9 = 15) |

Each bit costs one pass over the input, and there are 31 bits, so the time is O(n) with a fixed factor. The space is O(n) for the set of prefixes.
