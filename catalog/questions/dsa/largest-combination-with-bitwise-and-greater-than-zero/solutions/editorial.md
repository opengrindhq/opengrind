## Try every group

Go through every non-empty group of candidates. For each group, compute the bitwise AND of its members. If the AND is above 0, the group is valid, so keep the largest valid size. This is correct, because the statement asks about every group. But with n candidates there are 2^n groups, so it is only practical for a handful of entries. At 100,000 candidates it cannot finish.

## Count per bit

The AND of a group is above 0 exactly when some bit is set in every member of the group. So the largest valid group is the largest set of candidates that all share one bit. For each bit, the best group that uses it is simply every candidate with that bit set.

Every candidate is at most 10^7, which is less than 2^24, so only bits 0 to 23 can be set. For each of those 24 bits, count the candidates that have it. The answer is the largest of the 24 counts. Each candidate is read once per bit, so the time is O(n) and the space is O(1).

Walkthrough on example 1: `candidates = [10, 3, 14, 7, 11]`.

| Bit (value) | Candidates with it set | Count |
|---|---|---|
| 1 | 3, 7, 11 | 3 |
| 2 | 10, 3, 14, 7, 11 | 5 |
| 4 | 14, 7 | 2 |
| 8 | 10, 14, 11 | 3 |

The largest count is 5, for the bit worth 2. Check: 10 & 3 & 14 & 7 & 11 = 2, which is above 0. The answer is 5.
