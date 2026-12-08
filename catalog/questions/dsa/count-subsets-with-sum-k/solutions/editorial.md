Each value in the array is either skipped or included. So the number of subsets that reach a total is the number that reached it before, plus the number that reached it using one less than the total, after including the new value.

**Check every subset.** Each choice of positions is a subset. Add up each one and count the ones that equal the target. This is correct, but with up to 100 values there are 2^100 subsets, so it can't finish.

**Count for each total.** Keep a list `ways`, where `ways[s]` is the number of subsets that add to `s`. Start with `ways[0] = 1`, for the empty choice. For each value, walk the totals from `k` down to the value, and add `ways[total - value]` to `ways[total]`. Walking downwards reads each old count before it changes, so no position is used twice. Take the modulo as you go. The time is O(n * k), and the space is O(k).

**Walkthrough.** Take arr `[1, 2, 3, 3]` and k = 6. After 1 and 2, sum 3 has one way, `{1, 2}`. The first 3 adds that one way to sum 6, giving `{1, 2, 3}`. The second 3 adds the two ways to make 3, which are `{1, 2}` and the first 3. Sum 6 ends with 3 ways.
