## Try every combination of kept values

The windows overlap, so one change touches up to `k` of them. Fixing one window can break its neighbours. So we first need to know what a finished array looks like.

Compare two windows one step apart. The next one drops a number, takes a number in, and keeps the rest. Both must have XOR zero, so the number that left and the number that came in must be equal. The picture below shows the two.

<figure data-figure="slide"></figure>

So numbers `k` apart must be equal. Write the array in rows of `k`, and each column must end up holding one value. Every window then holds one number from each column, so all windows have the same XOR. That XOR must be zero.

Now a solution is one value per column. Keeping a value costs the numbers in that column that differ from it. The direct way is to try every combination of values the columns hold.

A column can also take a value it doesn't hold, and then all its numbers change. That new value can be whatever makes the XOR zero. So the columns after it are free to keep their most common value.

The picture below runs this on eight numbers with `k = 3`. Each box holds the XOR made so far.

<figure data-figure="combinations"></figure>

It is correct, because every choice is tried. But each column of `n / k` numbers can offer that many choices, and there are `k` columns. That is O((n / k)^k) time. With 2,000 numbers and `k = 37`, it never finishes. The space is O(n + k).

## Group the positions, then DP over the XOR of the group values

Look at the tree again. Two different paths reached XOR 1, and the rest of the work was the same for both. How we made the XOR doesn't matter. Only the XOR and its cheapest cost do.

So keep one box for each XOR, holding the fewest changes that make it. All values are below 1024, so XORs of them are too, and 1,024 boxes are always enough. Smaller values need fewer: the next power of two above the largest. Take the columns one at a time and refill the boxes. This is dynamic programming, and the state is the XOR so far.

For a column of `size` numbers, there are two kinds of choice:

- **Keep a value `v` that `c` of them hold.** This costs `size - c`. It moves every box `x` to box `x XOR v`.
- **Give it a new value.** This costs `size`. The right value turns any XOR into any other, so every box can start from the cheapest one.

The second choice needs no loop over new values. One minimum covers them all.

In the picture below, the top boxes are the state before a column, and the bottom ones include it. Watch the arrows: each shows where a better number came from.

<figure data-figure="boxes"></figure>

Box 0 after the last column is the answer, 3.

### Why nothing is missed

Every finished array has one value per column. That value is either held by the column or new to it, and we try both. Two ways to reach the same XOR leave the same work ahead, so keeping only the cheaper one is safe.

Two near-misses are common. Keeping each column's most common value ignores the XOR. On `nums = [7, 2, 4]` with `k = 3` it makes no change, but 7 XOR 2 XOR 4 is 1. Trying only values already held fails on `nums = [1, 2, 4]` with `k = 3`. There one number must become a value that no column holds.

### Cost

Each column takes one pass over the boxes for its new value, and one for each different value it holds. All columns together hold at most `n` different values. So the time is O((k + n) × 1024), at most about 4 million steps. Two rows of boxes and one column of numbers are in memory at once, so the space is O(1024 + n / k).
