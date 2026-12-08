## Try every pair of boxes

Pick one box from Alice and one from Bob, and check whether swapping them makes the totals equal. Swapping `a` for `b` makes Alice's total change by `b - a`, and Bob's by `a - b`. So the totals are equal after the swap exactly when `2 * (a - b)` equals the current gap between the two totals.

Try every pair and return the first one that works. With `n` and `m` boxes that is O(n·m) time and O(1) space. The worst case is 100 million checks at 10,000 boxes on each side. It is correct, but the next approach does the same job in a few tens of thousands of steps.

## Look up the partner box

The condition `2 * (a - b) = gap` fixes `b` once `a` is known: `b = a - gap / 2`. The gap is always even when a trade exists, so the half is a whole number.

Build a set of Bob's sizes once. Then, for each box `a` that Alice has, compute `a - gap / 2` and check the set. The first hit is a working trade. This is O(n + m) time and O(m) space.

On the first example, Alice holds `[4, 1, 2]` (total 7) and Bob holds `[6, 3]` (total 9). The gap is -2, so half the gap is -1 and each partner is `a + 1`. For Alice's 4 the partner is 5, which is not in Bob's list. For her 1 it is 2, also not there. For her 2 it is 3, which is there. So the trade is 2 for 3.
