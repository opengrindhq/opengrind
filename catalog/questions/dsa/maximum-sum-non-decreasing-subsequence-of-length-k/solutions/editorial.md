## Extend every earlier element

Let `best[i][l]` be the largest sum of a non-decreasing run of length `l` that ends at element `i`. A run of length 1 is just the element itself. For a longer run ending at `i`, try every earlier `j` with `nums[j] <= nums[i]` and extend `best[j][l-1]` by `nums[i]`. The answer is the largest `best[i][k]`, or -1 if none exists.

This checks every pair, so it takes O(n^2 k) time and O(n k) space. With 300 elements and k up to 300, that is about 13 million steps, so it is the slowest approach here.

## Best sum per length, indexed by value

The slow step is finding the best earlier run that a new element can extend. Keep one table per length, indexed by the rank of each value among the distinct values. Table `l` answers: what is the best sum of a length `l` run seen so far that ends at a value at most `v`? Each table is a prefix-maximum structure, a binary indexed tree, so one query or update costs O(log n).

When element `x` arrives, go through the lengths from `k` down to 1. For length `l`, query table `l-1` for values up to `x`, add `x`, and store the result in table `l`. Going downward means the current element never extends itself. The answer is the largest entry in table `k`, or -1 if that table is empty.

Walkthrough on `nums = [4, 1, 3, 3, 6, 2]` with `k = 3`. When the 6 arrives, table 2 already holds 6 for the run 3, 3, which ends at a value at most 6. So table 3 gets 6 + 6 = 12. The final 2 can't extend a length 2 run ending at 2 or less, so 12 stays the answer.

Time is O(n k log n) and space is O(n k). The brute force is O(n^2 k) time and O(n k) space.
