## Check every pair

For each value `x` in `arr1`, walk over `arr2` and look at `|x - y|` for every `y`. If any gap is at most `d`, the value does not count. This is `O(n * m)` time and `O(1)` extra space, with `n` and `m` the two lengths.

At the stated limits that is at most 500 × 500 = 250,000 comparisons, which finishes quickly. So this version is a fair answer here, not a wrong one.

## Order arr2 and check the neighbours

Sort a copy of `arr2`. For a value `x` of `arr1`, the entry closest to `x` is either the first entry that is not below `x` or the entry just before that one. Any entry further away in the ordering cannot be closer than one of these two, so checking the pair around the insertion position is enough.

For each `x`, the lookup is a binary search over the sorted copy. Sorting costs `O(m log m)`, and the `n` lookups add `O(n log m)`, so the total is `O(m log m + n log m)` time and `O(m)` space for the sorted copy.

Walk through the first example, `arr1 = [6, 3]`, `arr2 = [2, 9]` and `d = 1`. The sorted copy is `[2, 9]`.

- For `x = 6`, the insertion position is 1, between 2 and 9. The gaps are `|6 - 2| = 4` and `|6 - 9| = 3`. Both are greater than 1, so 6 counts.
- For `x = 3`, the insertion position is also 1. The gaps are `|3 - 2| = 1` and `|3 - 9| = 6`. The gap to 2 is exactly `d`, not more, so 3 does not count.

The distance value is 1.
