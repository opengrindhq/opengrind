## Scan the array for each query

A query names an index, and its partners are the other indices that hold the same number. We don't know where they are. And because the array is a circle, each one can be reached in two directions.

The simplest way is to read every index for every query. Skip the query's own index and any other number. For each partner, work out the distance both ways:

- Straight along the array, it is the difference between the two indices.
- Round the other way, it is the rest of the circle: `n` minus that difference.

Keep the smaller one, and keep the smallest over all partners. If there are no partners, the answer stays -1.

The picture below runs this on the second example. Watch query 5: index 0 is 5 steps away along the array, but only 1 step across the end.

<figure data-figure="read-every-index"></figure>

It is correct, because no partner is skipped. But most reads find another number, and every query reads the whole array again. With 100,000 indices and 100,000 queries, that is 10 billion reads. The time is O(n q), where `n` is the length of `nums` and `q` the number of queries. Apart from the answers, it uses O(1) space.

## Find each index's neighbours among equal values

Searching for the partners is the slow part, so do it once for all numbers. Read the array and add each index to a list for the number it holds. A hash map keeps those lists, so finding the right one takes one lookup.

<figure data-figure="same-value"></figure>

Each list is already in increasing order, because we read the array from left to right.

Now every index has its partners beside it, but a number may have thousands of copies. Measuring all of them for each index would be slow again. We don't need to.

Stand on one index and walk forward. The first copy you meet is the next one in the list. Any later copy is farther along the same walk. Walking back is the same, with the previous one. So only two partners can be the closest: the next and the previous.

The list wraps as the array does. After its last index comes its first, and before its first comes its last.

The picture below measures both walks for every index. Watch the copies that get crossed out: each lies past one of the two we measure.

<figure data-figure="two-neighbours"></figure>

In the code, `(after - i) % n` is the walk forward. When the walk crosses the end of the array, `after - i` is negative, and the remainder adds `n` back. The other languages add `n` themselves first, because their remainder can be negative.

### Why nothing is missed

The shortest way to a partner goes either forward or back. Going forward, it can't reach any copy before the next one. Going back, it can't reach any before the previous one. So the smaller of those two distances is the smallest of all.

With two copies, the next and the previous are the same index, reached from both sides. With one copy, both would be the index itself, at distance 0. That is why a list of one is skipped and keeps -1.

Forgetting the wrap is the usual slip. On `nums = [7, 2, 7]`, the plain difference gives 2 for both ends. They are neighbours on the circle, so the answer is 1.

### Cost

Each index is added to one list and measured once, with two subtractions. Each query is then one read. That is O(n + q) time. The lists and the distances hold one entry per index, so the space is O(n).
