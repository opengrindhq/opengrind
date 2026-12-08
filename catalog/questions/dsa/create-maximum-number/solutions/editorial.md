## Try every subsequence

Pick any `i` digits from the first list and `k - i` digits from the second. Any two such picks can be woven into one list, and the best weave is the one that starts with the bigger remaining tail at each step. Try every pair of picks and keep the largest result. This is correct, because every answer is such a pair. But a list of 500 digits has more subsequences than there are atoms in the universe, so this only works for tiny lists. Time is O(2^(m+n)), space O(m+n).

## Try every split, then merge greedily

Every answer takes some `t` digits from the first list and `k - t` from the second, so try each `t` that fits. For one list and one count, the largest digits in order come from a stack. Walk the digits, and while the stack top is smaller than the current digit and you still have digits to drop, pop it. Finally, cut the stack to the count.

Then merge the two picks. At each step, take the first digit of whichever side has the bigger remaining tail. Comparing whole tails, not only the next digit, is what breaks ties correctly.

There are at most `k + 1` splits. Each costs a linear stack pass plus a merge. Time is O(k (m+n) + k³) in the worst case, because comparing two tails can cost up to k steps and the merge makes k of those comparisons. Space is O(m+n+k).

Walkthrough on `nums1 = [6, 1]`, `nums2 = [6, 7]`, `k = 3`. A split of 1 digit from the first list gives `[6]` and `[6, 7]`, which merge to `[6, 7, 6]`. A split of 2 digits from the first list gives `[6, 1]` and `[7]`, which merge to `[7, 6, 1]`. The bigger of the two is `[7, 6, 1]`, the answer.
