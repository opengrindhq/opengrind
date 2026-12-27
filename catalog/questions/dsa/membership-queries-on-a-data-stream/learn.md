## Pattern

Membership lookup: remember which values have been seen in a hash set, and ask it directly.

## Key insight

A query needs one yes or no about one value. If the value itself says where its yes or no is kept, a query looks in one place and never searches the stream.

## Questions that lead there

1. Show `question`. What should each blue query answer, and which arrivals can it see?
2. How would you answer with no cleverness at all? Show `search-list`, then step through it.
3. Which query read the most for its answer? Why couldn't it stop early?
4. How many comparisons is that for about 50,000 arrivals and then about 50,000 queries that all miss?
5. When 3 arrives the second time, what new thing do we learn?
6. So what is the least we need to know about each value?
7. Show `own-mark`, then step through it. How many values does each call look at?
8. There are about 2 billion possible values. Can we keep a mark for each one?
9. Show `which-bucket`, then step through it. Why is it safe never to open the other buckets?
10. Would the latest arrival alone be enough? Show `only-latest` and ask for the last answer before you step to it.

## Traps

- **Keeping only the latest arrival.** Ask what is still known about 3 once 4 arrives. Let them run `typical`: the last query should be true.
- **Searching a list in every query.** Ask what a query that misses has to read. Let them run `rising-stream`: it is far too slow.
- **A plain array with the value as its index.** Ask how long the array must be. With 100,001 places, `value-limits` runs off the end. With a place for every value, it would need about 2 billion.

## Prerequisites

- Writing a class that keeps its own data between calls.
- Lists, and what it costs to search one.
- Remainders, for the picture of the buckets.
