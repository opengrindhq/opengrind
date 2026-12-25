## Compare every pair of strings

A common string has two positions, one in each list. We don't know which strings are common, or where the second position is.

The simplest way is to compare every string of `list1` with every string of `list2`. When two match, add their positions. Keep the smallest sum so far and the strings that have it.

The picture below walks the fourth example. The grid has a row for each string of `list1` and a column for each string of `list2`, with positions beside the names. Each step compares one row. A match shows its index sum, green when it is the smallest so far and crossed out when it is larger.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But most of the work finds nothing: the picture makes 25 comparisons to find four matches. With `n` and `m` strings in the lists, that is O(n × m) time. Two lists of 1,000 need a million comparisons. Apart from the answer, the space is O(1).

## Store positions of one list, walk the other once

Take one string of `list2`, say milk. The strings of `list1` are all different, so milk matches one of them at most. There is no need to compare it with all five. We only have to ask: where is milk in `list1`?

A table that maps each string of `list1` to its position answers that in one lookup. A table that finds a value by its key like this is called a hash map.

Fill the table from `list1` first. Then walk `list2`, and look up each string:

1. If the table doesn't have it, it isn't common. Move on.
2. If it does, add the two positions.
3. A smaller sum than the best replaces everything kept. An equal sum adds this string. A larger sum changes nothing.

The picture below runs this on the same lists. Watch the grid: one lookup settles a whole column. Then watch rice. It is kept first, and thrown away when milk has a smaller sum.

<figure data-figure="lookup"></figure>

### Why nothing is missed

Every common string is somewhere in `list2`, so the walk reaches it. The table gives its only position in `list1`, so its sum is exact. After each step, the strings kept are all those with the smallest sum so far. At the end, that covers every common string.

Ties are where a near-miss breaks. With `["x", "y", "z"]` and `["z", "y", "x"]`, all three sums are 2. Code that acts only on a smaller sum returns just `z`, but the answer is all three.

### Cost

Filling the table takes one step for each string of `list1`. The walk takes one lookup for each string of `list2`. A lookup takes constant time on average, since a string has at most 30 characters. So the time is O(n + m). The table holds all of `list1`, so the space is O(n).
