## Scan the array for each query

A query gives us a count, such as "the third 4". It doesn't say where to look. The copies of `x` can be anywhere in `nums`.

The simplest way is to walk from the left and count copies of `x`. When the count reaches `q`, that index is the answer. If `nums` ends first, copy `q` doesn't exist and the answer is -1. The next query starts again from index 0.

The picture below answers the first example's five queries, one row for each. Watch how often the same numbers are read again.

<figure data-figure="scan"></figure>

This is correct, but 100,000 queries over 100,000 numbers can take 10 billion reads. With `n` numbers and `m` queries, that is O(n × m) time. Beyond the answer it keeps two counters and an index, so it is O(1) space.

## Record the matches once

Look at the green cells in that grid. They sit in the first, third and fourth columns, because the copies of `x` never move. Every query searches for the same few places.

So we find those places once, before any query. Walk along `nums` and write down each index that holds `x`. We call this list `positions`.

<figure data-figure="collect"></figure>

We read from left to right, so the indices go in from smallest to largest. The first entry is the first copy, the second entry is the second copy, and so on. No later step has to sort them.

Now a query needs no scan. Queries count from 1, but entries count from 0, so query `q` reads entry `q - 1`. The picture below answers the same five queries from the finished list.

<figure data-figure="answer"></figure>

Doing the shared work once, before the queries, is called precomputing.

### Why it's correct

Every index that holds `x` is written exactly once, and nothing else is. Entry `q - 1` has exactly `q - 1` copies of `x` before it, so it is copy `q`. If `q` is larger than the length of `positions`, there is no such copy, and -1 is right.

The usual slip is to read entry `q`. On `first-query-off`, `nums` is `[4, 8, 4, 9]` and query 1 asks for the first 4. Entry 1 gives index 2, the second copy, but the answer is 0.

The other slip is in the length check. Writing `q < count` in place of `q <= count` refuses the last copy. On the first example, query 3 then gets -1 when the answer is 3.

### Cost

Collecting reads each of the `n` numbers once. Each of the `m` queries then takes one comparison and at most one read. That is O(n + m) time.

If every number equals `x`, `positions` holds all `n` indices. So it is O(n) space, beyond the answer we return.
