## Count up from every value

Put the values in a set. For each value, count upward while the next value is in the set. This is correct, but a run is counted again from each of its numbers. One run of 100,000 values costs about 5 billion steps, so the worst case is O(n^2).

## Sort, then scan

Sort the distinct values, then walk through them. Grow the run when a value is exactly one more than the last, and start again at 1 when it is not. This is correct and easy to read. The sort costs O(n log n), so it misses the O(n) requirement.

## Count only from run starts

Each number belongs to one run. The trick is to count a run only from its first number, which is a value whose predecessor is missing from the set. Every other value is inside a run that is counted from its start, so it is never counted on its own. Building the set takes O(n), and the counts add up to at most n steps, so the total is O(n) time and O(n) space for the set.

Take `[8, 3, 9, 5, 4, 10, 6, 6]`. The set holds 3, 4, 5, 6, 8, 9 and 10. The values 3 and 8 have no predecessor in the set, so they are run starts. From 3 the count goes 3, 4, 5, 6 and stops at 7, a run of 4. From 8 the count goes 8, 9, 10 and stops at 11, a run of 3. The other values are skipped. The answer is 4.
