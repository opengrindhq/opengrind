## Spread each cluster from one range

With `n` ranges there are 2ⁿ ways to fill two groups, and most of them break the rule. Testing them one by one is hopeless, so look at what the rule forces.

Two ranges that share a whole number must stay together. So must ranges joined by a chain of such links. In the fourth example, `[2, 3]` and `[5, 6]` share nothing, yet `[1, 5]` shares a number with each. All three end up in one group. Call such a set a cluster.

To find a cluster, start from any range that has none. Check it against every range and add the ones that share a whole number. Then do the same from each range you added. When nothing new turns up, the cluster is complete.

The picture below does this on `[[7, 9], [2, 3], [12, 13], [5, 6], [1, 5], [8, 10]]`. Watch range 3 join range 1 through range 4.

<figure data-figure="spread"></figure>

Now count. A cluster moves as one piece, so it has two choices: the first group or the second. No two clusters share a number, so one cluster's choice never limits another's. The picture below makes the three choices in turn.

<figure data-figure="choices"></figure>

So each new cluster doubles the count, and `k` clusters give 2ᵏ ways. Take the remainder modulo 10⁹ + 7 at every doubling, so the number stays small.

The slow part is the checking. Every range is compared with every range, as the filled grid shows. That is O(n²) time, or 10 billion checks for 100,000 ranges. The list of clusters takes O(n) space.

## Sort by start, count the clusters

We don't need to know who is in each cluster, only how many clusters there are. Reading the number line from left to right, a new cluster begins wherever a range starts past everything seen so far.

So sort the ranges by start and walk through them once. Keep `reach`, the largest end so far.

- **The range starts at or before `reach`.** Some earlier range covers that start, so they share it. The range joins the cluster.
- **It starts after `reach`.** It shares nothing with any earlier range, so a new cluster begins and the ways double.

The picture below walks the same six ranges. Watch which side of the red line each bar starts on.

<figure data-figure="walk"></figure>

The first approach made 36 checks on this list. The walk makes six comparisons.

### Why one number is enough

When a range starts after `reach`, every later range starts there or further right. So none of them can link back to the old cluster, and it is complete.

When a range starts at or before `reach`, the range that set `reach` started no later. It covers the new start, so the two really share a number.

### Two easy slips

Keep the largest end, not the latest one. In `[[1, 100], [2, 3], [50, 60], [99, 200]]`, the range `[2, 3]` ends at 3, but `[1, 100]` still covers 50. Comparing with 3 starts a cluster that isn't there, and the count comes out as 8 instead of 2.

Ranges that only touch stay apart. `[1, 3]` and `[4, 6]` sit side by side but share no whole number, so there are 4 ways. Joining a range that starts one past `reach` would give 2.

### Cost

Sorting takes O(n log n) time, and the walk adds O(n). The sorted copy takes O(n) space.
