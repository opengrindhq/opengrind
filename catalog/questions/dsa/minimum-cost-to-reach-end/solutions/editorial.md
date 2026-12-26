## Try every jump

A cheap jump now can lead to an expensive one later. So how do you choose? Always taking the cheapest next jump goes wrong, as the picture below shows.

<figure data-figure="cheapest-next"></figure>

Instead, find the cost of every index: the least total to reach it. Index 0 costs 0. Any route to index `j` ends with one jump, from an index at most `k` back. So try each of those:

`dp[j] = the smallest of dp[i] + |arr[j] - arr[i]|`

Here `dp` holds the costs, and the last one is the answer. Building each answer from saved earlier ones is called dynamic programming.

<figure data-figure="fill"></figure>

It misses nothing. Jumps only go forward, so every cost we read is already final. And every index in reach is tried.

In this example the longer jump won each time, but that is luck. On heights 0, 9, 1, 20, 2 with `k = 3`, the best route uses jumps of 2. Trying only jumps of 1 and `k` returns 16 instead of 2.

Each index reads up to `k` costs. That is O(n · k) time and O(n) space. With 100,000 indices and `k` just as large, it is about 5 billion reads.

## Split by height

The slow part is finding the smallest total in reach. We can't keep one running minimum, because each total changes with the height we land on.

**But whether a jump goes up or down, its total splits into a part from index `i` and a part from index `j`.** The first part never changes:

- `arr[i]` is at most `arr[j]`: `(dp[i] - arr[i]) + arr[j]`
- `arr[i]` is higher: `(dp[i] + arr[i]) - arr[j]`

So each index keeps two numbers, its cost minus its height and its cost plus its height. Watch the second step, where two higher indices compete.

<figure data-figure="split"></figure>

### Each side is one block

We still need the smallest number among the lower indices only, and among the higher ones only. Sort the indices by height once. Then the lower ones sit together on the left, and the higher ones on the right.

<figure data-figure="blocks"></figure>

Equal heights belong to both blocks. That is safe, because both sums then give the same total.

### Reading a block quickly

A block can hold thousands of numbers. So build a tree over the row, where each circle holds the smaller of the two numbers under it. This is a segment tree. We keep one for each row.

<figure data-figure="tree"></figure>

### Why nothing is missed

Every index in reach is stored, and it sits in the block for its side. So it is compared with the right sum. An index out of reach is removed, so it can't win.

Both rules matter. Forget to remove old indices, and the first example returns 2 instead of 4. It jumps from index 0 to index 4, which is too far. Read a whole row instead of its block, and a jump can seem to cost less than nothing.

### Cost

Sorting takes O(n log n). Each index then stores two numbers, removes two and reads two blocks. Each of those touches at most a few circles on each level, 17 levels for 100,000 indices. That is O(n log n) time, whatever `k` is, and O(n) space. For a very small `k`, the first approach does less work.
