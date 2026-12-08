## Try every mask and keep the distinct results

Each subset is a choice of positions, one yes or no per value, so there are 2^n masks for n values. For each mask, build the subset as a sorted tuple and add it to a set, which drops repeats. This is correct, and with n at most 10 it is only 1,024 masks, so it is fast at the limits. Time is O(2^n · n log n) and space is O(2^n · n).

## Sort, then build subsets with backtracking that skips repeats

Sort the list, so equal values sit next to each other. Build subsets one value at a time. Record the current subset, then for each later position, add its value and build on from the position after it.

The repeats are the only difficulty. At one level of the build, two equal values next to each other would start the same subset twice. So at each level, skip a position whose value equals the one just before it, but never when this position is the first choice at this level. A repeat one level deeper is still allowed, which is how a subset can use the same value twice.

Time is O(n · 2^n), since there are at most 2^n subsets and each takes O(n) to copy. Space is O(n) for the recursion, plus the output.

On the first example, `nums = [4, 4, 1]`, sorted to `[1, 4, 4]`. The build records the empty subset. At the first level, `1` starts a subset, and `4` starts another. The first `4` is a first choice, so it is allowed. The second `4` at the same level is skipped, since it repeats the one before it. One level deeper, after the first `4`, the second `4` is allowed, giving `[4, 4]`. The result is the empty subset, `[1]`, `[4]`, `[1, 4]`, `[4, 4]` and `[1, 4, 4]`.
