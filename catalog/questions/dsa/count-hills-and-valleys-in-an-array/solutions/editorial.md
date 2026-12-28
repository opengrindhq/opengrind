## Merge equal runs, then check each entry

A hill with a sharp top is easy to spot: its value is higher than both neighbours. A flat top is harder. Each value on it has a copy of itself beside it.

### What goes wrong with direct neighbours

The first idea is to compare each value with the two directly beside it. Count it when both are lower, or both are higher.

The picture below runs that idea on `[2, 4, 4, 1, 3, 3, 6, 5]`. Watch the two 4s. They stand between a 2 and a 1, so together they are a hill.

<figure data-figure="beside-only"></figure>

The idea finds the valley at 1 and the hill at 6. It misses the flat hill, because neither 4 is higher than the other.

We could scan past the copies, left and right, from every position. But then both 4s would find 2 and 1, and one hill would count twice. A long flat stretch would also be scanned again from each of its positions, up to O(n²) steps.

### Give each group one entry

Both problems come from the copies, and the copies tell us nothing new. A group of equal neighbours counts once, so one entry is enough for it.

Walk the list and build a second one, `runs`. Add a value only when it differs from the last entry. Watch the copies get crossed out while `runs` grows.

<figure data-figure="one-entry-each"></figure>

This is called merging runs, where a run is a stretch of equal neighbours. No two neighbours in `runs` are equal now. So the nearest different value on each side is simply the entry beside it.

### Check each entry once

The direct-neighbour check now works on `runs`. An entry higher than both neighbours is a hill. An entry lower than both is a valley. An entry with one lower and one higher neighbour is a slope, so it adds nothing.

The picture below checks every entry between the two ends. The row under the columns shows which group of `nums` each entry stands for.

<figure data-figure="judge-each"></figure>

### Why it's correct

Every group has exactly one entry, so no hill or valley counts twice. The order of the groups is unchanged, so each entry still has the right value on either side. The first and last entries miss a neighbour, so the loop skips them.

Remove only copies that are side by side. In `[1, 100, 1, 100, 1, 100, 1]` every value repeats, but no two equal values touch. Keeping each value once would leave `[1, 100]` and count 0. The answer is 5.

### Cost

Building `runs` looks at each value once, and the check looks at each entry once. That is O(n) time. When no neighbours are equal, `runs` is as long as `nums`, so it takes O(n) space.

The space can shrink to O(1). The check only needs the last different value before a group, the group's own value and the next different value. Three variables can hold those during one walk.
