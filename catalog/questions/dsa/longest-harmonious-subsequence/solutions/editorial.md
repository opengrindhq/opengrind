## Sort, then slide a window

Sort the list. Any harmonious subsequence uses two neighbouring values, so after sorting, all its elements sit in one stretch of the list. Slide a window over the sorted list: move the left end forward whenever the window's ends are more than one apart. When the ends differ by exactly one, the window is harmonious, and its length is a candidate. Keep the largest.

Time: O(n log n), dominated by the sort. Space: O(1) beyond the sort.

## Tally each value and pair it with the next

Count how many times each value appears. For a value `x` with a neighbour `x + 1`, the best harmonious subsequence built from `x` and `x + 1` keeps every copy of both. Its length is the two tallies added together. The answer is the largest such sum.

Walk through `nums = [4, 4, 6, 5, 5, 5, 7]`. The tallies are 4 → 2, 5 → 3, 6 → 1 and 7 → 1.

- Values 4 and 5: 2 + 3 = 5.
- Values 5 and 6: 3 + 1 = 4.
- Values 6 and 7: 1 + 1 = 2.

The largest sum is 5.

Time: O(n), one pass to count and one pass over the distinct values. Space: O(n) for the tallies.
