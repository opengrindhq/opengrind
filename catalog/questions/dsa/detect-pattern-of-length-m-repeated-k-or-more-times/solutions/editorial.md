## Check every starting point

We know how long the block is, but not where it starts or which values it holds.

So try every start. Take the `m` values there as the block. Then check that the next `m × k` values are that block, written `k` times. Position `start + j` must hold the same value as position `start + j % m`, its place in the first copy.

The picture below runs this on the last example, with `m = 2` and `k = 3`. Each row is one start, with its block written three times. Green cells agree with the list, and a cross marks the first one that doesn't.

<figure data-figure="every-start"></figure>

It is correct, because every start with room for all the copies gets checked. But look at the rows. They overlap, so the same positions are compared again for the next start.

There are up to `n` starts, and each may need `m × k` comparisons. That is O(n × m × k) time and O(1) space. We would like to look at each position once.

## Count matches in a row

Forget where the block starts, and look at one value inside a repeat. What do we know about the value `m` places ahead? It sits at the same spot in the next copy, so the two are equal.

The picture below shows the three copies first. Then it joins each value to its equal, `m` places ahead.

<figure data-figure="copies"></figure>

Every copy except the last has a next copy. So `k` copies give `m × (k - 1)` equal pairs, and their left ends sit side by side. Here that is 2 × 2 = 4.

Now we need no start and no block. Walk the list once, comparing `arr[i]` with `arr[i + m]`. Count the equal pairs in a row, and go back to 0 at an unequal one. If the count reaches `m × (k - 1)`, the answer is `true`.

In the picture below, the second row is the list moved `m` places left, so each column is one comparison. Watch the count at position 1, where the pair differs, and then watch the bracket grow.

<figure data-figure="slide"></figure>

### Why the count is enough

Take `m × (k - 1)` equal pairs in a row. Together with the last `m` values they reach, they cover `m × k` values. Each value equals the one `m` places ahead, so each block of `m` equals the next block. That is `k` copies.

It works the other way too. Any `k` copies leave that many equal pairs in a row, so the walk can't miss them.

The pairs must be in a row. On `arr = [1, 1, 2, 1, 1, 3]` with `m = 1` and `k = 3`, there are two equal pairs, and two are needed. But an unequal pair comes between them, and no value appears three times in a row. Without going back to 0, the code wrongly returns `true`.

### Cost

Each position `i` needs one comparison, and there are at most `n - m` of them. That is O(n) time. We store one count and a few positions, so it is O(1) space.
