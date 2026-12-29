## Try every block as the target

All blocks must end up with the same text, but nobody says which text. We have to choose it. Call it the target.

A copy never makes new text, so the target must be a block that is already in the word. What does one target cost? A block that already holds it costs nothing. Every other block must be overwritten, and one operation overwrites only one block.

So the cost is the number of blocks that differ from the target. That many copies are also enough: copy a block that holds the target over each of the others.

The simplest way is to try each block as the target and keep the smallest cost. The picture below does this for `word = "mimikorakoko"` and `k = 2`. Watch how the green and orange cells share each row of the grid.

<figure data-figure="every-target"></figure>

This is correct, because it tries every possible target. But it compares every block with every other block.

With `b = n / k` blocks, that is b² comparisons of up to `k` letters each, or O(n² / k) time. A word of 100,000 letters with `k = 1` needs 10 billion comparisons, which is too slow. The list of blocks takes O(n) space.

## Count the blocks and keep the most common

Every block is either kept or overwritten, so the cost is the total minus the blocks kept. The cheapest target is therefore the text that the most blocks hold. We only need to know how many times each text appears.

A hash map stores a count under each text. Cut the word into blocks from left to right, and add 1 to the count of each block's text.

The picture below runs this on the same word. Watch `mi` take the lead first, then lose it.

<figure data-figure="one-pass"></figure>

### Why it is correct

After the pass, every count is exact, because each block added 1 to one count. Say the largest count is `most`. Any target leaves at least `total - most` blocks to overwrite, one operation each. Aiming for the most common text needs exactly that many.

If two texts share the largest count, either works. In `"cacbcacb"` with `k = 2`, both `ca` and `cb` appear twice, so the answer is 4 − 2 = 2.

Three shortcuts look right and fail:

- **Use the first block as the target.** On `"xyababab"` with `k = 2` it costs 3, because `xy` appears only once. Aiming for `ab` costs 1.
- **Return the number of different texts minus one.** On `"mimikorakoko"` that gives 2. But one copy fixes one block, and both `mi` blocks need their own. The answer is 3.
- **Move one letter at a time.** On `"zzzzzz"` with `k = 2` this finds 5 pieces `zz`, but the word has only 3 blocks. Move by `k`.

### Cost

Each letter is read a fixed number of times: once to cut its block, and once to look the block up. That is O(n) time on average. The map holds at most every block of the word, so it takes O(n) space.
