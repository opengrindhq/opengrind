## Try each gap start from the left

You choose which letters of `t` to delete, and there are far too many choices to try. But the score counts only the first and last deleted positions.

So once two letters are gone, deleting everything between them costs nothing extra. It can only help, because fewer letters are left to match. **We can always delete one solid block.** What stays is a prefix (the first letters of `t`) and a suffix (its last letters). Either may be empty.

The block has about m²/2 possible positions, where m is the length of `t` and n the length of `s`. Reading through `s` again for each one is far too slow. Instead, find out once where each prefix and each suffix can go.

Start with the prefixes. Match each letter as early in `s` as you can. The picture below does this on the fourth example, `s = renewed` and `t = redrew`. Watch `pre`: entry `a` is where the first `a` letters end in `s`.

<figure data-figure="front-reach"></figure>

The suffixes work the same way from the back. Match each letter as late as you can, to leave room for the prefix. Entry `b` of `suf` is where the letters from position `b` on can start.

<figure data-figure="back-reach"></figure>

Now one comparison checks a block. Keep the first `a` letters and everything from `b` on. They fit together in `s` when `pre[a] < suf[b]`. The score is `b - a`.

For each prefix, scan the suffix starts from left to right and stop at the first that fits. A later one would only delete more. In the picture below, each step fills one row of the grid.

<figure data-figure="scan"></figure>

This is correct, but a scan can cross most of `t` for every prefix. That is O(n + m²) time, with O(m) space for the two lists. For two strings of 100,000 letters, it can mean billions of comparisons.

Look at the crossed cells. Each row starts by crossing out columns that the row above had already ruled out.

## Earliest prefix ends, latest suffix starts, two pointers

Keep one more letter in front, and the prefix ends later in `s`. **A suffix that started too early for the shorter prefix is too early for the longer one too.** So `b` never has to go back.

Build `pre` and `suf` as before. Then let `a` grow one letter at a time. At each `a`, move `b` right only while its suffix starts at or before the end of the prefix. The gap between them is the block to delete.

The picture below runs this on the same example. Watch the columns: one that fails is crossed out in every row below it.

<figure data-figure="slide"></figure>

Two positions that only move forward like this are called two pointers. The best gap is 2: keep `re` and `ew`, and delete the `dr` between them.

### Why nothing is missed

Every prefix that fits gets its turn. For each one, `b` stops at the first suffix that fits, which gives the smallest block for that prefix. The columns `b` skipped had failed for a shorter prefix, or start inside the prefix itself.

`b` can't run off the end either. The empty suffix is stored as starting at `n`, just past `s`, so it always fits.

Three mistakes come close:

- **Keeping the longest prefix and deleting the rest.** On `trap-keep-the-tail`, `s = ab` and `t = xb`, no prefix fits, so this deletes both letters and scores 2. Keeping the `b` at the end scores 1.
- **Letting both parts use one letter of `s`.** The suffix must start strictly after the prefix ends. On `all-same-letters`, `s` is four a's and `t` is seven. Allowing a shared letter gives 2, but the answer is 3.
- **Letting `b` fall behind `a`.** On `spare-letter`, `s = balloon` and `t = bon`, the `o` has two places to go. Without `b = max(b, a)`, the prefix and suffix both keep the `o`, and the gap comes out as -1.

### Cost

Building each list reads `s` and `t` once. After that, `a` and `b` only move forward, at most m steps each. That is O(n + m) time. The two lists have at most m + 1 entries each, so the extra space is O(m).
