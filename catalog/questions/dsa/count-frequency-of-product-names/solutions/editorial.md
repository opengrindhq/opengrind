## Count each name with a scan

Copies of a name can sit anywhere in the list. So we can't know a name's count until the last entry has been read.

The simplest way is to take each distinct name and read the whole list, counting its copies. Then put the name in the group for that count. At the end, sort the groups by count and the names inside each group.

The picture below does this for `sofa, lamp, sofa, lamp, rug`. Each row of the grid is one full reading of the list, for one name.

<figure data-figure="scan-each"></figure>

Every count is right, because every reading sees the whole list. The cost is in the grey cells. Each of them looks at a name, finds it is a different one, and learns nothing that is kept.

With `n` names and `d` distinct ones, that is O(n × d) time. If 100,000 names are all different, it makes 10 billion looks. The names kept in the groups take O(n) space.

## Count in one pass, then group

A reading for `sofa` passes over every `lamp` and forgets it. Instead, give each name its own running count. Then any entry we read is useful: it adds 1 to the count of its own name.

The counts need to be found by name, quickly. A hash map does that: it stores a value under a key, and finds it again in about one step. Here the key is the name and the value is its count.

Watch the counts in the picture below. When the second `sofa` arrives, its count already covers the first one.

<figure data-figure="count-once"></figure>

Now we have name → count, but the answer needs the names for each count. So build a second map the other way round, count → names. Each name goes straight to the line for its count.

<figure data-figure="file-by-count"></figure>

The groups hold the right names, but they stand in the order they were met. The last step puts them in order. Take the counts from smallest to largest, and sort the names of each group.

<figure data-figure="put-in-order"></figure>

### Why it's correct

Each entry adds 1 to exactly one count, so after the pass every count is exact. Each distinct name then goes into one group, the one for its count. Two names share a group only when their counts are equal.

Both sorts are needed. Leave out the sort by count and the groups come out in the order each count was first met. On `a, b, a, c, c, c, d, d, d, d` the first group would be `a`, which appears twice, before `b`, which appears once.

Sort the names as they are, with no change of case. `PEN` comes before `Pen`, because uppercase letters have smaller character codes.

The code can do the sorting in different places. The C++ version uses an ordered map, which keeps its keys sorted as they are added, so its groups need no sort at the end.

### Cost

Counting reads each of the `n` names once, and filing touches each distinct name once. The sorting costs the most. In the worst case every name is different and all of them share one group, so the time is O(n log n). The counts and the groups hold each distinct name, so the space is O(n).
