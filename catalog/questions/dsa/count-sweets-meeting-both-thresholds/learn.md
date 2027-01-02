## Pattern

Offline queries: answer them in an order that makes one test free, and count the other with a Fenwick tree (binary indexed tree).

## Key insight

Take the largest X first. Then a sweet that passes the sweetness test keeps passing it, so sweets only ever join. Each answer is the number joined minus those with expiry at or below Y.

## Questions that lead there

1. Show `question`. Why does the sweet with sweetness 7 not count for the first query?
2. How would you answer the queries with no cleverness at all? Show `scan`, then step through it.
3. How many checks is that for 100,000 sweets and 100,000 queries?
4. All the queries are known at the start. Do we have to answer them in the order given?
5. Suppose the next query has a smaller X. Which sweets that passed before could fail the sweetness test now?
6. So which order of X is best? Show `largest-x-first`, then step through it.
7. Among the joined sweets, which ones do we take off? Is an expiry equal to Y one of them?
8. Sweets keep joining. How could we count expiries at or below Y without looking at every joined sweet? Show `blocks`, one part at a time.
9. Which blocks change when one sweet joins, and which are read for one query? Show `count-with-blocks`, then step through it.

## Traps

- **Leaving out a sweet exactly at X.** At least X includes X. Let them run `sweet-equal-threshold`.
- **Counting an expiry equal to Y.** The search for Y must go past every equal expiry. Let them run `one-sweet-miss`.
- **Returning the counts in sorted order.** Each count belongs at its query's own position. Let them run `example-1`.
- **Numbering places from 0.** The size of block 0 is 0, so a store there never moves on. Ask what `i & -i` gives for 0, then let them run `one-sweet-match`.

## Prerequisites

- Sorting positions by a value, so the original position is kept.
- Binary search for the first place above a value.
- Adding up a few blocks instead of every item.
