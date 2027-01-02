## Try every length

Copies may overlap, and they may sit in different parts of the string. So we can't tell at a glance how long a piece can be and still occur three times.

The simplest way is to try every length. For one length, read the string and keep track of the current block: one letter repeated, as long as it goes. Once the block has at least that many letters, every new letter ends one more copy. Count it for that letter.

The picture below runs this on the first example. Each step is one length, one row of the grid. Watch the two count columns on the right.

<figure data-figure="every-length"></figure>

This is correct, because each pass counts every copy of its length. But every length reads the whole string again. With `n` letters that is O(n²) time and O(1) space, since there are only 26 counts. At 500,000 letters it is about 250 billion steps, far too slow.

## Keep the three longest blocks per letter

Take one letter and line up its blocks, longest first. Suppose a piece fits in the fourth block. Then it also fits in the three longer ones, and that is three copies already. So the fourth block is never needed, and neither is any block after it.

That leaves three numbers per letter: `longest`, `second` and `third`. We can collect them in one pass.

The picture below does this on the last example. Watch where each length lands in its letter's row, and what happens to the last block.

<figure data-figure="keep-three"></figure>

Now split three copies over those blocks. There are only three ways:

- **All three in the longest block.** Each copy starts one letter after the one before, so two letters must be spare. The length is `longest - 2`.
- **Two in the longest, one in the second.** Two copies need one spare letter, and the third copy must fit in the second block. The length is `min(longest - 1, second)`.
- **One in each block.** The piece must fit in the shortest of the three. The length is `third`.

The picture below tries all three ways for both letters. Count the green cells: each one is the start of a copy.

<figure data-figure="three-ways"></figure>

The answer is the largest of these lengths over all letters. A length below 1 is no piece at all, so skip it. If nothing is left, as in `abc`, return -1. A missing block counts as 0, which makes its own cases drop out in the same way.

### Why nothing is missed

A one-letter piece can't contain a change of letter, so every copy lies inside one block. If a length has three copies anywhere, it has three in its letter's three longest blocks. Those copies are split in one of the three ways, and each way gives its longest possible length.

Two slips give a wrong answer:

- **Looking only at the longest block.** On `ccccdcccc` that returns 2. Two copies of `ccc` in one block and one in the other make the answer 3.
- **Using `longest - 1` for one block alone.** On `mmmmm` that returns 4, but `mmmm` has only two copies there. The answer is 3.

### Cost

The pass reads each letter a fixed number of times. Placing a block among three kept lengths is constant work, so the time is O(n). We store three lengths for each of 26 letters, whatever the size of the string, so the space is O(1).
