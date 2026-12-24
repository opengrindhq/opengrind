## Try every subarray and every deletion

One bad value can sit between two good stretches. Deleting it joins them, but we get only one deletion, and we don't know which part to pick.

The simplest way is to try everything. Take each part, which is a subarray, and add it up. Then delete each of its values in turn, and keep the most the part can leave. A part with one value can't lose it, because nothing would be left.

The picture below does this on `[-4, 6, -2, 5]`. Each cell of the grid is one part: its row is the start, its column the end. The value whose deletion helps most is crossed out.

<figure data-figure="every-part"></figure>

It is correct, because no part and no deletion is skipped. But there are about n²/2 parts, and each needs up to n additions and n deletions. That is O(n³) time and O(1) space. For 100,000 values it would never finish.

## Keep two running bests

Look only at the parts that end at one place. First suppose nothing is deleted. The best part either carries on from the best one that ended a place earlier, or starts fresh at this value. Keeping one sum like this is called Kadane's algorithm.

Now suppose one value is deleted. Either it is the newest value, or it came earlier. The picture below shows both cases for parts that end at the -7 in `[4, -3, 2, -7]`.

<figure data-figure="two-cases"></figure>

Each case adds to a sum we already had one place earlier. So two sums are enough:

- `keep` is the best sum of a part ending here with nothing deleted.
- `skip` is the best sum of a part ending here with one value deleted.

The picture below walks `[4, -3, 2, -7, 5]`. Watch the red value, the one that is deleted. At the -7, deleting it now beats having deleted the -3, so the -3 comes back.

<figure data-figure="walk"></figure>

The code works out `skip` before `keep`. Deleting the newest value needs `keep` from one place earlier, before that value joined it. With the two lines swapped, `[4, -3, 2, -7, 5]` gives 5, but the answer is 8.

### Why nothing is missed

Every part ends at some place. If a value was deleted, it was the newest one or an earlier one, and `skip` compares both. So the largest `keep` or `skip` seen is the answer.

One kind of deletion needs no case of its own: deleting a part's first value. What is left is just a shorter part with nothing deleted, and `keep` already covers it.

### When every value is negative

At least one value must be left, so `best` starts at the first value, not at 0. On `[-3, -8]` a version that starts at 0 returns 0, but the answer is -3. At the first value, `skip` is minus infinity, because deleting a part's only value is not allowed.

### Cost

Each value takes two additions and a few comparisons, so this is O(n) time. Only `keep`, `skip` and `best` are stored, so it is O(1) space.
