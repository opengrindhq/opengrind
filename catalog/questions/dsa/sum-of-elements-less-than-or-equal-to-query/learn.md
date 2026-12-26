## Pattern

Sort once and add up once. Then use binary search on the sorted values for each query.

## Key insight

After sorting, the values that count for a query are always one front part. The sum of each front part, its running total, is the same for every query, so work them all out once. Each query then only has to find where its front part ends.

## Questions that lead there

1. Show `question`. For query 0, which values count? Does 0 itself count?
2. How would you answer one query with no trick at all? Show `every-value`, then step through it.
3. A value is too large. Can you stop there? What would have to be true of `arr`?
4. How many looks do 100,000 queries on 100,000 values take?
5. Suppose the values were sorted. Where would the ones that count sit? Show `front-part`, then step through it.
6. Does the sum of the first 3 sorted values depend on the query?
7. How do you get the sum of the first 4 values from the sum of the first 3? Show `front-totals`, then step through it.
8. Now you have those boxes. What does a query still need to find?
9. The middle value counts. What do you know about the values before it? And if it is too large, what about the ones after it?
10. Show `search`, then step through it. For query -5, where do lo and hi meet, and what is in that box?

## Traps

- **Leaving out equal values.** Ask whether a value equal to the query is at most the query. Let them run `equal-run-trap`.
- **Sorting the queries.** Ask which query each answer belongs to after that. Let them run `query-order-trap`.
- **Stopping early without sorting.** Ask what happens when a large value comes before a small one. Let them run `unsorted-mix`.
- **Starting hi at the last index.** Ask which box would answer a query that every value counts for. Let them run `example-1`: query 7 returns 9 instead of 16.
- **Sums in 32 bits.** Ask how large a sum can get. In C++ or Java, let them run `full-max`.

## Prerequisites

- Sorting an array and reading it in order.
- Adding values up one by one.
- Halving a sorted list to find a place in it.
