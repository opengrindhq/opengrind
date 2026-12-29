## Sort the places on every query

Two things move at once. Every query asks for one position further down the ranking, and new places keep changing who stands there.

The simplest way is to store the places in a list and count the queries. When query number `i` comes, sort a copy of the list from best to worst. Then return the place at position `i`.

The picture below runs this on the fourth example, one call per step. Watch the last two queries. They sort the same four places twice, only to read two positions side by side.

<figure data-figure="sort-each-query"></figure>

It is correct, since the sorted copy is the ranking. But each query costs O(n log n) time. With 25,000 places and 15,000 queries, that is far too slow. The list takes O(n) space.

Keeping one sorted list would save the repeated sorting. Still, each new place would push every place after it one step along, which is O(n) per add.

## Best places in one heap, the rest in another

A query reads one position, and the next query reads the one just after it. So cut the ranking there. After `k` queries, the best side holds the best `k` places, and everything else is the rest.

Each call moves the cut very little:

- **A query** makes the best side one bigger. The strongest of the rest crosses over, and it is the answer.
- **An add** must leave the best side the same size. The new place joins it, and then the weakest place there crosses to the rest. That may be the new place itself.

So we only ever need the weakest of the best side and the strongest of the rest. Neither side has to be fully sorted.

A heap does exactly this. It keeps one extreme item on top, and adds or removes an item in O(log n). The best side is a min-heap, with its weakest on top. The rest is a max-heap, with its strongest on top. This pattern is called two heaps.

The picture below runs it on the same calls. Watch the colours in the full ranking: green and blue never mix, and each query moves the cut one place right.

<figure data-figure="two-sides"></figure>

### Why it's correct

Every place on the best side ranks above every place in the rest. An add keeps this true, because the place that crosses is the weakest of the best side. A query keeps it true, because the place that crosses is the strongest of the rest. So after `k` queries the best side is exactly the best `k`, and its weakest is number `k`.

Adding a new place straight to the rest breaks this. In the fourth example, cove and dune both rank above park after the first query. Only one of them could cross on the next query, so park would wrongly be second. The answer is cove.

The other trap is the tie. On equal scores the smaller name ranks better, so the weakest place is the one with the larger name. Both heaps need that rule. The picture below leaves it out, with zeta and alpha both scoring 5.

<figure data-figure="score-only-trap"></figure>

### Cost

An add does three heap operations. A query does two and reads one top. Each heap operation is O(log n), so every call is O(log n) time. The two heaps hold each place once, so the space is O(n).
