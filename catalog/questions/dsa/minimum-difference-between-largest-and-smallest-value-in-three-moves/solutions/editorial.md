## Try every three to change

A move can turn a value into anything, so there seem to be endless ways to use one. There aren't, once we look at the values we leave alone.

A changed value can be set equal to one we kept. Then it never widens the gap. So only the kept values matter: the gap is their largest minus their smallest. Unused moves gain nothing, so we may as well use all three.

That gives a simple method. Choose every set of three positions to change, measure the gap of the rest, and keep the smallest. With three or fewer values, everything can change and the gap is 0.

The picture below runs this on `[7, 1, 9, 4, 12]`. Changing three of five leaves a pair, and the grid has one cell for every pair.

<figure data-figure="every-choice"></figure>

It is correct, because no choice is skipped. But there are about n³/6 choices, and each one scans the list, so it takes O(n⁴) time. The Python version keeps a list of the unchanged values, which is O(n) space. The others keep only the lowest and highest. For 100,000 values that is hopeless.

## Sort, then compare the four blocks

Which choices can we skip? Fix the smallest value we keep. The rest of the kept values are at least that large, so the closest ones are the next ones up. Any other choice reaches at least as high, and its gap is no smaller.

So sort the values. For each smallest kept value, one measurement is enough. In the picture below, watch each step measure one cell and cross out the rest of its row. The brute force measured ten pairs; here four are enough.

<figure data-figure="smallest-kept"></figure>

In general we keep n − 3 values, and they sit side by side in sorted order: one unbroken block. The three changed values lie outside it, some at the bottom and the rest at the top. Three changes split between two ends in only four ways: 0 and 3, 1 and 2, 2 and 1, or 3 and 0.

A longer list has wider blocks, but still four splits. The picture below shows them on eight values.

<figure data-figure="four-splits"></figure>

### Why all four are needed

It is tempting to change the three largest values. That is only the first split. On `[1, 50, 51, 52, 53]` it keeps 1 and 50, a gap of 49, while the answer is 1.

Checking just the two extreme splits fails too. On `[52, 0, 100, 50, 51]` they give 50 and 48. The tight group 50, 51, 52 sits in the middle, so changes are needed at both ends. The answer is 1.

### Short lists

With four or fewer values, at most one is left unchanged, so the answer is 0. Return it before reading any block, because a list that short may not have the places the code reads.

### Cost

Sorting takes O(n log n) time, and the four checks take constant time. The total is O(n log n) time. The sorted copy takes O(n) space.
