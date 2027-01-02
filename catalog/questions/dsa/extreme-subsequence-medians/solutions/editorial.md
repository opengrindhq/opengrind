## Try every group

One group's median is easy: sort the group and read it. What's hard is that we don't know which group has the largest median, or the smallest.

So try every group of `k` numbers. Sort each one, read its median, and keep the largest and smallest seen. The picture below does this on `nums = [6, 2, 9, 4, 7]` with `k = 4`. Watch the bottom row: it collects the median of each group.

<figure data-figure="each-group"></figure>

It is correct, because no group is skipped. But the number of groups explodes. Choosing 15 numbers out of 30 can be done in about 155 million ways.

With C(n, k) for the number of groups, the time is O(C(n, k) × k log k). The group being built takes O(k) space.

Look at that bottom row again. Only 4 and 6 ever came up. The values 2, 7 and 9 were never a median. If we knew why, we could skip the groups altogether.

## Sort, then check each value

Where a number stood in `nums` doesn't change any median. Any `k` numbers form a subsequence, and the median sorts them anyway. So sort the whole list first.

Now look at one value and ask whether it can be a median. In a sorted group of `k`, the median has `below = (k - 1) // 2` chosen values before it. The rest, `above = k - 1 - below`, come after it. So **a value can be a median only if the sorted list has at least `below` values before it and `above` values after it**.

The picture below checks each value in turn. Watch the crosses: they fall only at the two ends. What is left in the middle can be a median.

<figure data-figure="enough-sides"></figure>

The first value that passes is the smallest median. The last one that passes is the largest.

### Why both can be reached

Ruling values out isn't enough. We also need a group that gives each answer.

For the smallest median, choose the first `k` sorted values. For the largest, choose the last `k`. Each answer then has exactly the right number of values on both sides. Equal values cause no trouble, because we count places in the sorted list, not different values.

### Cost

Sorting takes O(n log n) time, and the checks add one pass over the list. The sorted copy takes O(n) space.

## Sort, then read two places

The checks always fail for the first `below` values and the last `above` values, and pass for everything between. So we don't need to check at all.

After sorting, the smallest median is at position `below`, counting from 0. The largest is at position `n - 1 - above`. Read those two and return the largest first.

### Traps

For even `k`, the two sides are not equal: `above` is one more than `below`. Using `k // 2` for `below` reads the upper middle value. On `nums = [10, 20, 30, 40]` with `k = 2`, that returns `[40, 20]` instead of `[30, 10]`.

Another trap is to look only at `k` neighbours in the unsorted list. A subsequence may skip numbers. On `nums = [1000000000, -1000000000, 0]` with `k = 2`, the best pair is the first and the last number, which are not neighbours.

### Cost

Sorting still takes O(n log n) time, but the two answers now take constant time. The sorted copy takes O(n) space.
