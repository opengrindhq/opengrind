## Scan every interval for every query

For each query, check every interval. If the query lies between that interval's left and right ends, the interval is a candidate. The answer is the smallest candidate size, or -1 when there is none. This is correct, because every interval is checked for every query. It repeats the same work for each query, though. With 100,000 intervals and 100,000 queries, that is 10 billion checks, so it is too slow for the largest inputs.

Time `O(n * m)`, space `O(1)` beyond the answers.

## Sweep the queries with a min-heap

Sort the intervals by their left end. Sort the query positions by query value, and walk them from smallest to largest. Before each query, push every interval whose left end is at or below the query into a min-heap keyed by size. Then pop tops whose right end is before the query. Those intervals have ended, and they can never hold a later query, because the queries only go up. The top is now the smallest open interval, so it is the answer. If the heap is empty, the answer is -1. Write each answer back at the query's original position.

The answer is correct because every interval in the heap has started at or before the query, and once the top is clean, the top has a right end at or after the query, so it contains the query. Since the heap is ordered by size, the top is the smallest interval that has started and not ended. Buried expired intervals may stay in the heap for a while, but they only leave once they reach the top.

Time `O(n log n + m log m)`, space `O(n + m)`.

On Example 1, `intervals = [[4, 8], [2, 3], [6, 7], [9, 9]]` and `queries = [5, 2, 9, 1]`. The sorted intervals are [2, 3], [4, 8], [6, 7], [9, 9]. The sorted queries are 1, 2, 5, 9.

| Query | Pushed | Expired and popped | Heap top after cleanup | Answer |
|---|---|---|---|---|
| 1 | none | none | empty | -1 |
| 2 | [2, 3] size 2 | none | [2, 3] size 2 | 2 |
| 5 | [4, 8] size 5 | [2, 3] (ended at 3) | [4, 8] size 5 | 5 |
| 9 | [6, 7] size 2, [9, 9] size 1 | none at the top | [9, 9] size 1 | 1 |

The interval [4, 8] ended before 9, but it sits under the top, so it stays until it reaches the top. The answers in original order are 5, 2, 1, -1.
