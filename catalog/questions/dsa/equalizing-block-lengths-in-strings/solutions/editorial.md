## Try every common length

Every block must end up the same length, but nobody tells us which length. We only know that blocks can grow and never shrink.

The simplest way is to try them all. First split the string into blocks and write down each block's length. Then take each common length `target`, from 1 up to the length of the string. A block of `length` letters needs `target - length` more. Add those up and keep the smallest total.

Some lengths can't work at all. If a block is already longer than `target`, no added letter can help, so we skip that length.

There is no need to go past the length of the string. Every block fits within it, and a larger target only costs more.

The picture below tries every length on `abbbaa`. Watch the totals under the boxes.

<figure data-figure="every-length"></figure>

Lengths 1 and 2 are crossed out, because `bbb` is already longer. From 3 on, every length works. Each one after 3 costs 3 letters more than the one before: one more for each block.

This is correct, but slow. A random string of 100,000 letters has about 50,000 blocks, and we try 100,000 lengths. That is O(n²) time. The list of block lengths takes O(n) space.

## Pad every block to the longest

The totals in that picture show which length wins. Below the longest block, nothing works. Above it, every extra step adds a letter to every block. So the best common length is the longest block's own length, and we never need to try another.

That leaves two small jobs. The first is to measure the blocks. Start at a block's first letter `i`, and move `j` right while the letter stays the same. The block has `j - i` letters, and the next block starts at `j`. Splitting a string into stretches of equal letters like this is called run-length grouping.

<figure data-figure="find-blocks"></figure>

The second job is to take the longest length and add up what each block is missing. In the picture below, the green boxes are the letters we add. Count them and you have the answer.

<figure data-figure="pad"></figure>

### Why it's correct

The longest block can't shrink, so the common length is at least `longest`. Each block therefore needs at least `longest - length` letters. Adding exactly that many makes every block `longest` long, so no smaller total is possible.

Adding letters never joins two blocks, because each added letter matches its own block. The neighbours still differ.

### Where it goes wrong

- **Counting one letter per short block.** A block may be missing several. On `aaaabb` that mistake returns 1, but `bb` needs 2 letters.
- **Counting all the `a`s against all the `b`s.** This joins blocks that are apart. On `aaabbbaaa` it returns 3, but all three blocks already match, so the answer is 0.

### Cost

Each letter is read once while measuring the blocks, and each block is visited a fixed number of times after that. So it takes O(n) time. The list of lengths takes O(n) space, since a string like `abab` has a block for every letter.

The list can go too. The final string would have `blocks × longest` letters, and `n` of them are already there. So the answer is `blocks × longest - n`. That needs only the number of blocks and the longest length, both found in one pass with O(1) space.
