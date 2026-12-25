We only need to know which value is more common. But no query tells us a value, and none compares just two of them.

Suppose we could compare two indices. The simplest plan compares every pair, so each index learns how many others share its value. A comparison will turn out to cost two queries, so that is about `n * n` queries. For 100,000 values that is 10 billion, and the limit is 200,000.

Most of that work is wasted. There are only two values, so comparing every index with index 0 is enough. An index either holds the same value as index 0, or it holds the other one.

## Compare each index with index 0

How can queries compare two indices? Ask about index 0 together with three other indices. Then swap index 0 for index `i`, keep the same three, and ask again. Only one index changed, so any difference in the results comes from it.

The picture below shows why the results can be trusted. Watch how far one swap can move.

<figure data-figure="results"></figure>

The same value leaves the count of ones alone, so the result stays the same. The other value changes the count by one, and that always changes the result. So equal results mean equal values, and different results mean different values.

Now do this for every index from 1 on. We use indices 1, 2 and 3 as the three that stay. When `i` is one of them, we use index 4 in its place, because a query needs four different indices. The code sorts each four before it asks, to keep them in increasing order.

<figure data-figure="walk"></figure>

### What the counts decide

After the pass we know how many values are the same as the one at index 0, and how many differ. We also kept the first index that differs.

<figure data-figure="decide"></figure>

- More than half are the same: return 0.
- More than half differ: return the index we kept. With only two values, all the ones that differ are equal.
- Neither: it is a tie, so return -1.

An odd length can never tie. An even length can, and `even-tie` catches code that returns 0 when exactly half are the same.

### The trap: skipping the first indices

Indices 1 to 4 need their own choice of three, so it is tempting to skip them and count them as the same. On `skip-trap` that returns the wrong index.

<figure data-figure="skipped"></figure>

Four unchecked indices can move the count by up to four. That is enough to turn the answer around.

### Cost

Each of the other `n - 1` indices takes two queries, so we make `2 * (n - 1)`. That is two under the limit, and O(n) queries. We keep one count and one index, so space is O(1).
