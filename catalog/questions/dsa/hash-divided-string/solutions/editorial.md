## Search the whole string for each block

The steps are all given, so the work is in the details. Which letters belong to a block? And what happens when a sum goes past 25, the value of `z`?

Start with the first. Count positions and blocks from 0. The letter at position `i` is in block `i / k`, rounded down. So take one block at a time, go through the whole string, and keep only the letters of that block.

The picture below runs this on `cdzkyy` with blocks of 2. Watch how much of each line is crossed out.

<figure data-figure="scan-per-block"></figure>

The answer is right, because every letter is counted in exactly one block. But each block reads the whole string, and there are `n / k` blocks. That makes O(n² / k) time. With 1,000 letters and `k = 1`, it is a million reads to use 1,000 letters. The answer takes O(n / k) space.

## Sum each block and map it to a letter

The letters of a block stand side by side. Block 0 is the first `k` letters, block 1 the next `k`, and so on. So nothing needs searching for: one pass from left to right meets the blocks in order.

**A block's letter depends only on that block's letters, so each block gets a sum that starts at 0.**

Now the second detail, a sum past 25. The alphabet has 26 letters, so after `z` the count goes on from `a` again: 26 is `a`, 27 is `b`. Taking away 26 doesn't change the letter. Take it away as often as you can, and what is left is the remainder after dividing by 26. Code writes it as `total % 26`, said "total modulo 26".

The picture below runs the same example. Watch two things: the sum starts again at each new block, and 35 sits under the same letter as 9.

<figure data-figure="block-sums"></figure>

### Why it is correct

The blocks cover the string with no gap and no overlap, so each letter is added once, to its own block. A new sum for each block keeps the other blocks out. The remainder is always from 0 to 25, so it always names a letter.

The common slip is to set the sum to 0 once, before the first block. The first letter of the answer is still right, which hides the mistake. On `abcdef` with `k = 3`, the blocks sum to 3 and 12, so the answer is `dm`. Without the reset, the second sum is 15 and the code returns `dp`.

### Cost

Each letter is read once, so this is O(n) time. The answer holds one letter for each block, which is O(n / k) space. Apart from the answer, only a few numbers are kept.
