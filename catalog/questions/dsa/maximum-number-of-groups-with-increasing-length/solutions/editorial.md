## Build every number of groups in turn

A number with many uses looks valuable, but it fits only once in each group. So having plenty of uses isn't enough. They must belong to enough different numbers.

First, the lengths. The third group can't be shorter than 3, and any longer group can drop numbers until it is. So if `k` groups are possible, then `k` groups of lengths 1, 2, 3, up to `k` are possible too. Only those lengths need trying.

That gives a direct method. Try 1 group, then 2, then 3. In each try, build the longest group first, because it needs the most different numbers. Give each group the numbers with the most uses left, so that as many numbers as possible still have uses for the later groups. Stop at the first try that fails.

Taking the most uses left never blocks a later group. Say a plan picks one number while another, with at least as many uses left, sits out. If a later group has the second number but not the first, swap the two. If no group does, the second number has a use to spare, so it can take the place now.

The picture below does this for limits 3, 1, 2, 1 and 3. Watch the uses left after each try.

<figure data-figure="build-them"></figure>

Stopping there is safe: a plan with more groups would contain a plan with fewer.

This is correct but slow. For an answer of `k`, it builds about `k² / 2` groups and sorts up to `n` numbers for each one. That is O(k² · n log n) time. The uses left and the groups take O(n + k²) space.

## Add limits from smallest to largest

Instead of starting again for each count, ask what one more number can add. In the picture below, every column is a group. One more group costs one more full row.

<figure data-figure="one-more-row"></figure>

So a number adds one group at most, however large its limit is. And a number with a small limit can still finish a row, if earlier numbers have uses left over.

We don't need the groups themselves, only two counts: the uses so far, and the full rows. Having `groups + 1` rows takes 1 + 2 + … + (`groups` + 1) uses, which is `(groups + 1) × (groups + 2) / 2`. Go through the limits from smallest to largest and add each to a total. When the total reaches that amount, count one more group.

The picture below runs this on the same limits. Watch the orange uses wait until a later number completes their row.

<figure data-figure="fill-rows"></figure>

A choice like this, made once per item and never undone, is called greedy.

### Why the count can be built

Say we have `c` groups and the total covers `c + 1`. If the new number has at least `c + 1` uses, it fills the row alone.

If it has only `u` uses, it can join `u` groups. The other `c + 1 - u` groups each get a use left over from an earlier number. Place those first. An earlier number has at most `u` uses, and one of them is still left, so it is in fewer than `u` groups. So it is missing from more than `c + 1 - u` groups, and one of them is still waiting. The new number then joins the `u` groups that are left.

### Why no plan does better

Take the new number out of any plan with `k` groups. Each group loses at most one number, so `k - 1` groups can still be built without it. So no number is ever worth more than one group. And when we don't count a group, there really aren't enough uses for it.

### Traps

The order matters. The picture below reads the limits 100, 1 and 1 as given, without sorting.

<figure data-figure="wrong-order"></figure>

Here the leftover uses belong to the number with the largest limit, and it is already in every group. Sorted, the limits give 2, the right answer.

Adding up all the limits first fails for the same reason. In the third example, one number has 6 uses, enough for lengths 1, 2 and 3. But one number can build only one group.

The total can reach 100 trillion, so use 64-bit integers in C++ and Java.

### Cost

Sorting takes O(n log n) time, and the pass after it is O(n). The sorted copy of the limits takes O(n) space.
