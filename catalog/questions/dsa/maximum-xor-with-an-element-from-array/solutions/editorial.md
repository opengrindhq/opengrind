## Scan every number for every query

The best partner for `x` is often not the largest number allowed. In the first example, 9 beats 12 for `x = 6`. So we can't pick a partner by its size.

The simplest way is to try them all. For each query, skip the numbers above the limit, and XOR `x` with the rest. Keep the largest result. Start it at -1, so a query with no allowed number returns -1.

The picture below fills one cell for each check.

<figure data-figure="every-check"></figure>

No allowed number is skipped, so this is correct. But 100,000 numbers and 100,000 queries make 10 billion checks. That is O(n * q) time, which is too slow. Beyond the answers, it needs O(1) space.

## Sort, then answer with a binary trie as the limit grows

Forget the limits for a moment. Take one query that may use every number.

One bit of the XOR is worth more than all the bits below it together: 8 is more than 4 + 2 + 1. So decide the highest bit first. If some number has the opposite of `x`'s bit there, every number with the same bit is out. Then decide the next bit, among the numbers left.

To do this quickly, store each number as a path of its bits, highest first. Numbers that start with the same bits share the start of their path. This tree is a binary trie. Each node has at most two branches, 0 and 1.

The picture below uses two numbers, 12 and 5, and the query `x = 11` with limit 12, which allows both. Watch which branch is crossed out, and what happens when the opposite branch is missing.

<figure data-figure="walk"></figure>

The larger number, 12, lost at the very first bit. The orange bit is lost too, but nothing better was possible: the only number left had the same bit as `x` there.

### Add the limits

A walk can't see limits. If a number above the limit is in the trie, the walk may end on it.

So answer the queries from the smallest limit to the largest. Each limit allows everything the one before it did, and perhaps more. Numbers go into the trie and never have to come out. With the numbers sorted too, one position tells us which number goes in next.

The picture below takes the three queries of the first example in that order. Watch the tree: it only grows.

<figure data-figure="sweep"></figure>

Each answer is stored at its query's place in the input, so the results come back in the order asked.

### Why nothing is missed

When a query is answered, the trie holds exactly the numbers its limit allows. The walk leaves a branch only when the other one wins a higher bit. So the number it ends on gives the largest XOR.

Three slips break this:

- **A number equal to the limit is allowed.** With `nums = [5, 1]` and the query `[2, 5]`, the answer is 7, from the 5. Adding only numbers below the limit gives 3.
- **An empty trie means -1.** With `nums = [5, 9]` and the query `[3, 4]`, there is nothing to walk.
- **Values need 30 bits.** One billion is just under 2^30. Starting the walk at a lower bit loses the top of large numbers.

### Cost

Adding a number takes 30 steps, one for each bit, and so does a walk. That is O((n + q) * 30) for the trie. Sorting adds O(n log n + q log q), which is smaller here: a log of 100,000 is about 17. The trie holds at most 30 nodes for each number, so the space is O(n * 30), plus O(q) for the order of the queries.
