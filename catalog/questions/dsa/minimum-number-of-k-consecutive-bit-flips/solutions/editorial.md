## Greedy simulation

A flip that fixes one `0` may turn a `1` beside it into a `0`. With flips overlapping everywhere, it's hard to say where to start.

Start at the left end. Only one block covers position 0: the block that starts there. So if `nums[0]` is `0`, that block must be flipped. If it is `1`, that block must be left alone.

Now position 0 is settled, and we can't touch it again. Position 1 is in the same place: only the block starting at 1 can still change it. Every position gets its turn this way, from left to right.

The picture below walks the third example. Watch the blue cells: they are the bits each flip rewrites.

<figure data-figure="write-out"></figure>

If fewer than `k` bits are left when we meet a `0`, no block can start there. The picture below ends that way, on the second example.

<figure data-figure="no-room"></figure>

### Why it's the fewest

We never choose anything. Each position's bit decides whether its block is flipped. Flipping a block twice does nothing, and the order of flips doesn't matter. So at most one set of blocks works, and this walk finds it. If the walk gets stuck, no set works, and `-1` is right.

### Cost

Each flip rewrites `k` bits, and there can be up to `n - k + 1` flips. That is O(n * k) time. With 100,000 bits and `k = 20,000`, it can pass a billion rewrites, which is too slow. Working on a copy of the list takes O(n) space.

## Sliding window flip parity

The same bit gets rewritten again and again, only to be read once. So leave `nums` alone, and work out what a bit reads when we reach it.

Two flips over the same bit cancel out. So a bit doesn't need the flips themselves, only whether an odd or even number of them cover it. That odd-or-even fact is called parity.

The picture below draws each flip as a bar. At each step, look down the column we are on and count its blue cells.

<figure data-figure="bars"></figure>

Counting bars at every position would be slow again. But from one position to the next, only two things can change. A flip may start here, or the flip that started `k` places back may have just ended.

So carry one bit along, `active_flips`. It is `1` when an odd number of flips are over us. It turns over when a flip starts, and again when that flip ends. A list `flipped` keeps a note of where flips started, so we know when each one ends.

<figure data-figure="carry"></figure>

At position `i`, the code does this:

1. If `i >= k`, combine `flipped[i - k]` into `active_flips` with XOR, which turns the bit over when the note is `1`.
2. Read the bit as `nums[i] ^ active_flips`.
3. If it reads `0`, start a flip here, or return `-1` when `i + k > n`.

The flips that can still reach us are the last `k` starts, a window that slides along with `i`.

### Two easy mistakes

A block that ends exactly at the end of the list is allowed. On `nums = [1, 1, 0, 0]` with `k = 2`, the flip starts at 2, and `2 + 2` equals `n`. Testing `i + k >= n` would return `-1` instead of 1.

A flip must also stop counting. On six zeros with `k = 3`, the first flip covers positions 0 to 2. At position 3 it has ended, so the bit reads `0` and needs a second flip. Code that never ends a flip returns 1 there, and the answer is 2.

### Cost

Each position takes a few constant steps, so the time is O(n). The notes take O(n) space.
