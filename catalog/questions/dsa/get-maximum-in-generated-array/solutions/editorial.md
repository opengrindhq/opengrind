## Work out each value on its own

The rules tell you where a value comes from, but not what it is. To know the value at index 9, you first need the values at indexes 4 and 5.

The simplest way is to ask for them. A function `value(k)` calls itself for the one or two smaller indexes the rule names. It stops at indexes 0 and 1, whose values are given. Do that for every index up to `n`, and keep the largest result.

The picture below does this for `n = 5`. Watch index 2: every orange box is index 2, worked out from scratch.

<figure data-figure="calls"></figure>

This is correct, because every sum follows the rules. But no value is kept, so small indexes come back again and again. For `n = 100` it makes 2,448 calls to work out 101 values.

One value at index `k` takes fewer than `2k` calls, and there are `n` indexes. So the time is at most O(n²). The true growth is a little slower, near n^1.6. Each call moves to about half the index, so only O(log n) calls wait at once.

## Work out each value once, left to right

From index 2 on, a rule only ever reads values to its left. So go from left to right and store each value in a list. Whatever the next index needs is already there.

An even index `k` copies the value at `half = k // 2`. An odd index adds the values at `half` and `after = half + 1`, the two indexes on either side of half of `k`. Each new value is compared with `best`, the largest so far.

The picture below walks the first example, `n = 9`. Watch the arrows: they always start at a box that is already filled.

<figure data-figure="in-order"></figure>

Storing each answer so that later ones can read it is called dynamic programming.

### Why it's correct

The furthest index a rule reads is `after`. The first odd index is 3, and it reads index 2. For larger `k` the gap only grows, so `after` is always less than `k`. Every read finds a finished value, so every new value is right.

`best` starts at 1, the largest of the two given values. It is then compared with every index up to and including `n`, so it can't miss the largest.

### The traps

- **Doubling at an odd index.** The two values an odd index adds are equal at index 3, but not at index 5. The picture below shows this on `n = 6`.

<figure data-figure="doubled"></figure>

- **Stopping one short.** The loop must reach `n` itself. For `n = 11` the largest value, 5, sits at index 11. A loop that ends at 10 returns 4.
- **Forgetting `n = 0`.** The list is then just `[0]`. There is no index 1 to set, and the answer is 0, so return early.

### Cost

Each index takes at most two reads, one addition and one comparison. That is O(n) time. The list takes O(n) space. For `n = 100` the loop runs 99 times.
