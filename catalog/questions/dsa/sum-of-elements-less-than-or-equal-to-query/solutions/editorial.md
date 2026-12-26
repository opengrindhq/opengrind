## Scan the array for each query

The values that count can be anywhere in `arr`, and which ones count changes with each query. So the plain way is to look at every value again for every query, and add up the ones that are at most the query.

The picture below does this for the values 4, 1 and 9. Watch each row start again from the first value.

<figure data-figure="every-value"></figure>

It is correct because every value is compared with every query. A value that is too large tells us nothing about the next one, so the scan can't stop early.

That is O(n · q) time for `n` values and `q` queries, and O(1) extra space. With 100,000 of each, it is 10 billion looks, which is too slow.

## Sort once, add up once

What would tell us something about the next value? Order. The picture below shows the values as given and sorted, one query at a time. Watch where the green values sit.

<figure data-figure="front-part"></figure>

In sorted order, the values that count are always one front part. When a value is too large, every value after it is at least as large. So each answer is the sum of the first `k` values, for some `k`.

There are only `n + 1` front parts, from no values to all of them. Work out all their sums once, before looking at any query. These running totals are called prefix sums.

<figure data-figure="front-totals"></figure>

Now a query only has to find its `k`, the number of values that are at most the query. Test the middle value.

- If it is at most the query, it counts, and so does everything before it.
- If it is greater, it doesn't count, and neither does anything after it.

Either way, about half of the possible answers for `k` are gone. Repeating this until one is left is called binary search.

<figure data-figure="search"></figure>

### Why it's correct

The first `lo` values always count, and no value from index `hi` on does. Each look keeps both true and brings `lo` and `hi` closer. When they meet, exactly `lo` values count, and box `lo` holds their sum. For the query -5 they meet at 0, so the answer is 0.

### Four traps

**Equal values.** At most includes equal, so the test is `<=`. On `equal-run-trap`, the values 1, 3, 3, 3 with query 3 give 10. Using `<` leaves out all three 3s and returns 1.

**The order of the answers.** Sort the values, never the queries. On `query-order-trap`, answering sorted queries returns 1, 5, 14 instead of 14, 1, 5.

**Stopping early without sorting.** On `unsorted-mix` the first value is 5 and the first query is -1. Stopping at 5 returns 0, but -1 and -7 come later and add up to -8.

**Large sums.** A sum can reach 10^14. Keep the totals in 64-bit integers, or `full-max` fails in C++ and Java.

### Cost

Sorting takes O(n log n) time, and the running totals take O(n). Each query takes O(log n), at most 17 looks for 100,000 values. The total is O((n + q) log n) time. The sorted copy and the running totals take O(n) space.
