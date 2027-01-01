## Check every pair

Two conditions, two signs and four absolute values make this look harder than it is. Start by doing what it says.

For each pair, work out `|x - y|` and `|x + y|`. Their minimum must be at most the smaller of `|x|` and `|y|`. Their maximum must be at least the larger. Count the pairs that pass both.

The picture below runs this on the first example. The grid has one cell for every pair.

<figure data-figure="every-pair"></figure>

This is correct, because it tests every pair once. But 100,000 values make about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow.

## Sort the sizes and search

To skip pairs, we need a simpler test than those two conditions.

### One rule in place of two

Call a value without its sign its size. If `x` and `y` have the same sign, `|x - y|` is the gap between the two sizes and `|x + y|` is their sum. If the signs differ, the two swap. Either way, we get one gap and one sum.

The gap is never more than the sum. So the minimum in the conditions is always the gap, and the maximum is always the sum.

The picture below goes through the same six pairs. Watch the second line: it is green every time.

<figure data-figure="sizes-only"></figure>

The second condition asks for a sum of at least the larger size. That always holds, so we can drop it. The first asks that `larger - smaller <= smaller`. Move the smaller size across, and one rule is left:

**A pair passes when the larger size is at most twice the smaller.**

### Sizes in order

Neither the signs nor the order of the list matters to this rule. So replace each value with its size, and sort.

Now take one size as the smaller of the pair. Its partners come after it. They pass up to twice that size, and every size from there on is too big. So the partners that pass sit in one run, right after it.

The picture below uses `nums = [4, -2, 9, 3, -5]`. Each step draws a line at twice the current column. Later columns up to the line pass, and the red ones are out.

<figure data-figure="reach"></figure>

The code never walks along the run. It only needs `end`, the first position with a size above the limit. The sizes are sorted, so it checks the middle one and throws away half of the list, again and again. This is binary search. The number of partners that pass is then `end - i - 1`: the positions after `i` and before `end`.

### Why no pair is missed or counted twice

After sorting, every pair has an earlier and a later position. We count it only from the earlier one, where the size is the smaller or equal one. Two equal sizes work the same way: a size is always at most twice itself, even 0.

Watch the edge of the run. The rule says "at most", so a size exactly twice the other passes. On `nums = [1, 2]` the answer is 1, and a search that stops before the 2 returns 0.

### Cost

Sorting takes O(n log n) time. Then each of the `n` sizes does one binary search of O(log n) steps, so the total stays O(n log n). The sorted list of sizes takes O(n) space.

With 100,000 zeros, all 4,999,950,000 pairs pass. Keep the count in a 64-bit integer. The limit needs one too in some languages: twice 1,000,000,000 is close to the 32-bit maximum, and the sum of two sizes is just as large.
