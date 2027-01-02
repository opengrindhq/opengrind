## Check every sweet for every query

One query is easy: go through the sweets and count the ones that pass both tests. The trouble is that there are many queries, and each one moves both limits.

The simplest way does that same pass again for every query. The picture below runs it on the first example.

<figure data-figure="scan"></figure>

It is correct, because every sweet meets every query. But 100,000 sweets and 100,000 queries make 10 billion checks. That is O(N × Q) time, which is too slow. Apart from the answers it keeps one count, so the extra space is O(1).

## Sort queries by X and count with a binary indexed tree

We have all the queries before we start, so we may answer them in any order. Take the largest X first, and keep the sweets sorted from sweetest to least sweet.

Now X only gets smaller. A sweet that passed the sweetness test for one query passes it for every later query too. So each sweet joins at most once and never leaves. One test is gone, and only the expiry is left to check.

The joined sweets split into two kinds: expiry above Y, which we want, and expiry at or below Y. So the answer is the number joined minus the second kind. The picture below walks the first example this way. Watch the red expiries: they are what gets taken off.

<figure data-figure="largest-x-first"></figure>

The counts come out in the order of the walk. Each one must be written back at its query's own position.

### Count the expiries quickly

We still need the number of joined sweets with expiry at or below Y, while more sweets keep joining. Going through them all each time is as slow as before.

Put all the expiries in order and give each a place, from 1. A query then asks for the sweets in the first few places. Let each block hold the count for a short run of neighbouring places. This set of blocks is a binary indexed tree, also called a Fenwick tree.

The picture below shows what each block covers, then one read and one store.

<figure data-figure="blocks"></figure>

- **To read the first few places,** start at the last of them. Step down by the block's size until you reach 0.
- **To store a sweet,** start at its place. Step up by the block's size until you pass the last block.

The size is the smallest power of two in the block's number, which the code gets with `i & -i`. Here is the whole walk again, counted with blocks.

<figure data-figure="count-with-blocks"></figure>

### Why it is correct

When a query is answered, the joined sweets are exactly those with sweetness at least X. The blocks read cover every place up to the last expiry at or below Y, once each. So the subtraction leaves exactly the sweets that pass both tests.

Equal values are where it goes wrong. An expiry equal to Y fails the test, so it must be taken off. Searching for the first place that holds Y stops too early and leaves it in. On the test `one-sweet-miss` that returns 1, but the answer is 0.

### Cost

Sorting takes O(N log N + Q log Q) time. Each sweet is stored at most once and each query does one search and one read, all O(log N). In total that is O((N + Q) log(N + Q)) time. The sorted orders, the blocks and the answers take O(N + Q) space.
