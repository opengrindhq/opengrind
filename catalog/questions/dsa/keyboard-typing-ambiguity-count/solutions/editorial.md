## Go block by block

One string can come from many originals, and a long string can have more of them than we could ever write down.

### Write out every original first

Split `s` into blocks. A block is a stretch of equal letters that stand side by side, as long as it can be. So `xxyyyz` has three blocks: `xx`, `yyy` and `z`.

A block of 3 letters came from 1, 2 or 3 typed letters. It can't be 0, because something was typed there. So a block gives as many choices as it has letters.

We could try every choice for every block and write down each original. The picture below does this. Watch what the second block does to each string the first block gave.

<figure data-figure="build-originals"></figure>

This is correct, but it writes every original out. Each block of two letters doubles the list. With 100,000 letters in such blocks there are 2^50,000 originals, so this never finishes.

### Count them instead

Look at the tree again. Every original so far gets the same choices from the next block. So we need only how many there are, not what they are. We keep that number in `ans` and multiply it by the size of each block.

To find a block, `i` stays on its first letter and `j` moves right while the letters match. Then the size is `j - i`. The picture below runs this on the same string. Watch `ans`: it changes only when a block ends.

<figure data-figure="read-blocks"></figure>

### Why it's correct

**Nothing is missed.** Any original must give each block between 1 letter and its full size. The choice in one block never limits another, so every mix of choices is allowed.

**Nothing is counted twice.** Neighbouring blocks have different letters, so an original shows where each block starts and ends. Two different sets of choices differ in the size of some block, so the originals differ too.

Two slips to avoid:

- **Joining equal letters that are apart.** In `abab` the two a's have a `b` between them, so they are two blocks of size 1. The answer is 1. Counting letters over the whole string gives 2 × 2 = 4.
- **Losing the last block.** It ends because the string does, not because a new letter comes. The loop checks `j < n` first, so this block is counted like any other. In `xyzzzzzzzzz` the last block is the whole answer, 9.

### Keep the number small

The count doubles with every block of two letters, so it soon passes 1,000,000,007. The picture below shows where.

<figure data-figure="keep-small"></figure>

We take the modulus after every block. This is safe: a dropped 1,000,000,007 would only have been multiplied into more whole copies of itself, and those leave no remainder. Waiting until the end gives the same answer only if the full count fits in the variable. In C++ or Java, 63 blocks of two letters already overflow a 64-bit integer.

### Cost

`j` passes each letter once, and `i` jumps straight to where `j` stopped. So this takes O(n) time, even though one loop sits inside another. We keep a few numbers, so it takes O(1) space.
