## Sort each block and compare

What's hard here: a match may hold the letters of `s1` in any order, and `s1` has far too many orders to try each one.

But every match is exactly as long as `s1`. Call that length `m`, and the length of `s2` `n`. So only the blocks of `m` letters matter, and there are `n - m + 1` of them.

To compare without caring about order, sort both sides. Two strings are rearrangements of each other exactly when their sorted letters are equal.

The picture below runs this on `s1 = aab`, `s2 = abbcaba`. The grid has a row for each block, and each step reads one row.

<figure data-figure="sort-blocks"></figure>

It is correct, because no block is skipped. But two blocks side by side share all but one letter, and we read and sort the shared ones again each time. Sorting one block takes O(m log m), so the time is O(n × m log m). The sorted copies take O(m) space.

## Slide a tally of letters

The insight: when the block moves one place, one letter comes in and one goes out. So its letter counts can be updated instead of rebuilt.

Order doesn't matter, so counts say everything about a block. Keep two tallies of 26 counts. `need` counts the letters of `s1`, and never changes. `have` counts the letters of the block.

At each step, add one for the letter that comes in on the right. Once the block would be longer than `m`, take one off for the letter just before its start. When the block has `m` letters and `have` equals `need`, return `true`.

In the picture below, watch the grid. Sorting tinted all 15 of its letters. Here each step takes in one letter, in blue, and carries over the rest, in grey.

<figure data-figure="slide"></figure>

This is called a sliding window, here one of fixed length.

### Why nothing is missed

After each step, `have` holds the counts of exactly the block on view: every letter that came in and hasn't gone out. Equal tallies mean the same letters, each as many times, which is what a rearrangement is. The block stops at every start from 0 to `n - m`, so each one is compared.

### The traps

Compare counts, not just which letters are there. The first block above, `abb`, has both letters of `s1`, but only one `a`. A check for presence would wrongly accept it.

Keep the block at `m` letters. On `s1 = ab`, `s2 = axxb`, a window that only grows ends up holding both letters and returns `true`. The picture below shows the right code on it: the `a` has left before the `b` comes in, so the answer is `false`.

<figure data-figure="apart"></figure>

Include the last block, which starts at `n - m`. In the first picture it is the only match.

If `s1` is longer than `s2`, there is no block at all, so return `false` at the start.

### Cost

Counting `s1` takes `m` steps, and `m` is at most `n` once that check has passed. Each letter of `s2` comes in once and goes out at most once. Comparing two tallies is always 26 steps, however long the strings are. So the time is O(n). Both tallies have 26 counts, so the space is O(1).
