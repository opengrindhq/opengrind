## Largest aligned block at each step

A block can't start anywhere you like. Its first address must be a multiple of its size, and that rule fights with using big blocks.

The simplest answer gives every address its own `/32`. It covers the range exactly, but it is the longest list possible, up to 4 billion blocks. We want the fewest.

So take big blocks. The tempting rule is the biggest power of two that fits in the count left. The picture below tries it on ten addresses from 0.0.0.5. An address is one 32-bit number, and here that number is just its last part. Check each block against the dots.

<figure data-figure="count-only"></figure>

The counts add up, but the blocks aren't real. `0.0.0.5/29` holds 8 addresses, and blocks of 8 start only at 0, 8, 16 and so on.

### Two limits on the next block

The first address not yet covered is `cur`. No block may cover anything before the range, and everything in it before `cur` is done. So the next block must start exactly at `cur`.

Two limits then decide its size:

- **Where it starts:** `cur` must be a multiple of the size.
- **What is left:** the size can't be more than `n`, the count left.

Take the biggest size that passes both, move `cur` past it, and repeat. Taking the biggest allowed choice each time is called a greedy method. Watch which limit decides at each step.

<figure data-figure="walk"></figure>

The sizes grow while the start decides, then shrink once the count does.

### Why this gives the fewest blocks

Any two blocks are either separate, or one lies inside the other. They never overlap in part, because each starts at a multiple of its size.

Take any correct list. It has a block starting at `cur`, no bigger than ours. If it is smaller, the rest of our block's space is filled by other small blocks, all inside ours. Swapping them for our one block makes the list shorter. So the biggest block is always right.

### Finding the size without trying each one

How big a block may start at `cur`? Write `cur` in binary. A number is a multiple of 8 exactly when its last three digits are 0. So the answer is the value of its lowest 1.

The code gets that with `cur & -cur`. The picture below follows `cur` through the same five blocks.

<figure data-figure="lowest-one"></figure>

Then halve the size while it is more than `n`. Halving never breaks the first rule, since a multiple of 8 is also a multiple of 4.

A block of 2 to the power `k` is written with the prefix `32 - k`. That is why the code counts `k`.

### Two values that break it

Address 0.0.0.0 is the number 0, which has no 1 at all. But 0 is a multiple of every size, so its limit is 2^32, the whole space. Without that case the size is 0 and the loop never moves, as on `single-address`.

The count can be 2^32 as well, one more than 32 bits can hold. Use a 64-bit integer, or `whole-space` turns into a count of 0. In JavaScript, bitwise operators keep only 32 bits, so that version finds the lowest 1 by doubling.

### Cost

While the start decides, each block is at least twice the one before. Once the count decides, each is at most half. The whole space is one block, and the other 32 sizes are each used at most twice. So there are at most 64 blocks, whatever `n` is. Each takes at most 32 halvings, so the time is O(1). Besides the output, the space is O(1).
