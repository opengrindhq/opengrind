## Try every first group

Choose any `n` of the `2n` numbers for the first group. The rest form the second group. The gap between the two sums is `|total - 2 × first sum|`, so each choice can be judged by its sum alone. Checking every choice is correct: the smallest gap over all of them is the answer.

The trouble is the count. There are `C(2n, n)` ways to choose, and for `n = 15` that is about 155 million. Each choice also costs `n` additions. O(n · C(2n, n)) time, O(n) space.

## Meet in the middle

Split the numbers into a left half and a right half of `n` each. A half has at most `2^n` subsets, which is 32,768 when `n = 15`, so listing the sums of every subset of each half is cheap. Group each half's sums by how many numbers the subset uses, and sort every group.

A first group uses `k` numbers from the left and `n - k` from the right. So for each `k`, pair each left sum `a` in group `k` with the right sums in group `n - k`. For a right sum `b`, the gap is `|total - 2(a + b)|`. The best `b` sits next to the point where `2b` crosses `total - 2a`, so a binary search finds it and only the two neighbours need checking.

On `[1, 6, 2, 5]`, the halves are `[1, 6]` and `[2, 5]`, and `total` is 14. Take `k = 2`, so the first group is both left numbers. Its left sum is `a = 7`, and the right partner is the empty subset, `b = 0`. The gap is `|14 - 2 × 7| = 0`, which no split can beat, so the answer is 0.

Each half gives at most `2^n` sums, and sorting plus the binary searches cost O(2^n · n) time in total, with O(2^n) space for the lists.
