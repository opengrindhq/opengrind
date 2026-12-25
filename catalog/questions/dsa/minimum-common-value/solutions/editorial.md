## Compare every pair

A shared value can sit anywhere in either list, and at a different position in each. So we can't just compare the lists position by position.

The simplest way is to compare every value of `nums1` with every value of `nums2`. Keep the smallest value that has an equal, and call it `best`. It starts at -1, which means nothing has matched yet.

The picture below runs this on the fourth example. The grid has a cell for every pair: the row is a value of `nums1`, and the column is a value of `nums2`. Each step fills one row.

<figure data-figure="every-pair"></figure>

No pair is skipped, so no match is missed. But two lists of 100,000 values make 10 billion pairs. For lists of length `n` and `m`, that is O(n × m) time and O(1) space.

Most of that work ignores something we were told: both lists are sorted.

## Walk both lists

Look at the first value of each list. In the fourth example they are 1 and 2. Could the 1 match something later in `nums2`? No. Everything after the 2 is at least 2.

So one comparison settles the 1 against all of `nums2`. **When two values differ, the smaller one can't match anything left in the other list.** Drop it and look at the next value in its list.

Keep a position in each list, `i` in `nums1` and `j` in `nums2`. At each step there are three cases:

- **Equal:** this value is in both lists. Return it.
- **The value at `i` is smaller:** drop it, and move `i` on.
- **The value at `j` is smaller:** drop it, and move `j` on.

In the picture below, watch the grid. A dropped value takes the rest of its row or column with it. Brute force filled all 25 cells, but here six comparisons are enough.

<figure data-figure="walk"></figure>

Moving a position through each list like this is called two pointers.

If the lists share nothing, the walk ends when one list has no values left. Nothing remains to match, so the answer is -1. The next picture shows that on the second example.

<figure data-figure="runs-out"></figure>

### Why the first match is the smallest

A value is dropped only when nothing in the other list can equal it, so no match is ever lost. When two equal values meet, everything still in the lists is at least that big. So no smaller match can come later, and we can stop.

The common slip is to move both positions when the values differ. That also drops the larger value, which may still have a match ahead. On `nums1 = [1, 2, 50]` and `nums2 = [50, 60]`, it drops the 50 in the first step. It then returns -1, but the answer is 50.

### Cost

Every step before the last drops one value, and there are only `n + m` values. Each step takes constant work, so this is O(n + m) time. We store two positions and the two values being compared, so it is O(1) space.
