## Scan the array for each query

For one query, walk all of `arr` and add up every value that is at most the query. Do that for each query. This is correct, and it is easy to write. But with 100,000 values and 100,000 queries it does about 10 billion checks: O(n*q) time, O(1) extra space.

## Sort once, keep running totals, search per query

The values at most a query form a front part of the sorted list. So sort a copy of `arr`, then build running totals: total `k` is the sum of the first `k` sorted values.

For each query, find how many sorted values are at most it. That count is the first index whose value is greater than the query, and a binary search finds it in O(log n). The answer is the running total at that count.

On the first example, `arr = [4, -2, 7, 0, 7]`, the sorted values are -2, 0, 4, 7, 7. The running totals are 0, -2, -2, 2, 9, 16.

Query 0: two values are at most 0, so the answer is the total at 2, which is -2.
Query 7: all five values qualify, so the answer is the total at 5, which is 16.
Query -5: no value qualifies, so the answer is the total at 0, which is 0.

Sorting costs O(n log n). Each query costs O(log n). Total time is O(n log n + q log n), and the running totals take O(n) space. Answers keep the query order because each one is written in the order its query was read.
