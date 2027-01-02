## Compare every pair of cuts

There are many blocks to merge, and many orders to merge them in. Trying the moves one by one gets out of hand quickly.

So look at what a move can't do. It never changes an array's total, because the block is replaced by its own sum. If the two totals differ, the arrays can never be equal, and the answer is -1.

Now lay each array out as blocks, end to end, each as long as its value. Where a block ends there is a cut. Its position is the running total, the sum of everything up to there. A merge joins neighbouring blocks, so it removes the cuts between them. No move adds a cut.

Equal arrays have cuts in the same places. So only a cut that both arrays have at the start can stay. The picture below shows this on example 4, then merges across every other cut.

<figure data-figure="cuts"></figure>

The question is now a count: how many running totals do the two arrays share?

The simplest way is to list both arrays' totals. Then take each total of `b` and search the list of `a` for it. In the picture below, each step fills one column of the grid.

<figure data-figure="every-cut"></figure>

This is correct, but each search may read all of `a`'s list. With `n` and `m` elements that is O(n × m) time. Two arrays of 100,000 elements could need billions of comparisons. The two lists take O(n + m) space.

## Match running totals

Each search asks only one thing: does `a` have a cut at this number? A set answers that in one lookup, however many cuts it holds.

So go through `a` once and put each running total in a set. Then go through `b`, keep its running total, and count the ones the set holds. The picture below runs this on the same example. Watch for the green lines: each one is a cut both arrays keep.

<figure data-figure="lookup"></figure>

A running total is also called a prefix sum, and this is a prefix sum matched through a hash set.

### Why nothing is missed

A cut that only one array has must go, since the other array can never gain it. So the answer can't be more than the shared count. We also reach that count: merge across every cut that isn't shared, and both arrays have the same blocks.

Every value is positive, so the running total always grows. No total appears twice in one array, and no cut is counted twice.

Don't skip the first check. On `a = [1, 2]` and `b = [1, 3]` both arrays have a cut at 1, so the count is 1. But the totals are 3 and 4, and the answer is -1.

Don't compare the elements themselves either. `[1, 2, 3, 4]` and `[4, 3, 2, 1]` hold the same four values, but their only shared cut is at the very end. The answer is 1.

### Cost

Each element is added and looked up a fixed number of times, so this takes O(n + m) time on average. The set holds one total for each element of `a`, which is O(n) space.

The set can go too. Both lists of totals only grow, so you can walk them side by side and always step the array whose total is smaller. When the totals are equal, count one and step both. That is the same time with O(1) space.
