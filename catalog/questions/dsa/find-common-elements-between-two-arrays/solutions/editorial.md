## Scan the other list for each position

Whether a position counts depends only on the other list. Its value may be anywhere in there, or nowhere.

The simplest way to know is to look. Take each position of `nums1` and compare its value with `nums2` from the left. If a match turns up, count the position and stop. Then do the same for `nums2`, scanning `nums1`.

The picture below runs this on the second example. Each cell compares one position from each list. The first steps work along a row, and the later ones down a column.

<figure data-figure="scan-each"></figure>

This is correct, because it checks exactly what the question asks. Stopping at the first match matters. A scan that goes on and counts every match adds the same position more than once. On `nums1 = [3, 3, 5]` and `nums2 = [5, 6, 3, 3]`, that mistake gives `answer1 = 5`, but `nums1` has only 3 positions.

Now look at the 5 and the 8. Each one crosses out a whole row just to learn that its value is missing. In the worst case both directions compare every pair, so the time is O(n × m), where `n` and `m` are the two lengths. With 100 values each, that is at most 20,000 comparisons, which is fine here. Lists of 100,000 would need up to 20 billion. The space is O(1), for two counters.

## Check each position against a set

A scan finds where a value is. We never use that. Each position needs only a yes or a no: is this value in the other list?

A **hash set** answers that question in about one step, however many values it holds. So put each list into a set first. Then walk `nums1` and ask the set of `nums2`, and walk `nums2` and ask the set of `nums1`.

In the picture below, each list sits beside the set it asks. Watch the two 6s in `nums1`: the set holds 6 once, and both positions still count.

<figure data-figure="ask-the-set"></figure>

### Why it's correct

A set drops repeats, but it holds every value of its list. So its yes or no is always the same as a full scan's. The repeats we must count are in the list we walk, and we walk the list itself, never its set.

That is where a near miss goes wrong. It finds the values the two lists share and returns how many there are, for both answers. On `nums1 = [3, 3, 5]` and `nums2 = [5, 6, 3, 3]`, the shared values are 3 and 5, so it returns `[2, 2]`. The right answer is `[3, 3]`, because each 3 is a position of its own.

The two answers can also differ from each other. In the first example `[7, 7, 1]` counts 3 positions, while `[1, 9, 7, 4]` counts 2. So each list needs its own walk.

### Cost

Building the sets takes one step per value, and so does each walk. That is O(n + m) time on average. The two sets hold at most `n + m` values, so the space is O(n + m).

The values here go only from 1 to 100. An array of 101 yes/no flags for each list would do the same job, with a fixed amount of space.
