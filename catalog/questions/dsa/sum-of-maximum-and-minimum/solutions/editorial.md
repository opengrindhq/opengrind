## Sort, then take the ends

Sort a copy of the array. The smallest value is now first and the largest is now last, so the answer is the first value plus the last value. This is correct and short to write, but sorting takes O(n log n) time and O(n) space for the copy, much more work than the question needs.

## One pass, keeping the least and greatest

Start both running values at the first element. Then read each remaining element once. If it is below the least so far, it becomes the least. If it is above the greatest so far, it becomes the greatest. Each element only needs comparing with the two running values, so one pass finds both extremes. Return their sum.

The start value must come from the data. A start of zero breaks on arrays that are all negative (the greatest stays at zero) and on arrays that are all positive (the least stays at zero), and skipping the first element breaks when the first element is the smallest.

Walk through the array 4, 1, 9, 2. Start with least 4 and greatest 4. Read 1: it is below 4, so the least becomes 1. Read 9: it is above 4, so the greatest becomes 9. Read 2: it is between 1 and 9, so nothing changes. The sum is 9 + 1 = 10.

Complexity: one pass with constant work per element gives O(n) time and O(1) space. Each element needs at most two comparisons. A pairwise variant compares elements in pairs first, about 3 comparisons for every 2 elements, which answers the minimum-comparison follow-up.
