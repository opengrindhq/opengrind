## Check every letter for every row

Every row ends at the same letter, but every row starts at a different one. The hard part is knowing which letters belong to which row.

The last row uses the first `n` letters, so no row needs a letter beyond those. The simplest way is to look at all `n` letters for every row, and decide for each one.

To decide, count back from the `n`-th letter. For `n = 3`, C is number 1, B is number 2 and A is number 3. Row `i` is the last `i` of these letters. So it keeps a letter when its number is `i` or less.

The picture below runs this for `n = 3`. The grid has a cell for every row and every letter. Watch which cells get crossed out.

<figure data-figure="look-at-all"></figure>

It is correct, because a letter is kept exactly when it is one of the last `i`. We look from left to right, so the kept letters come out in alphabet order.

Three of the nine looks were wasted, and always at the start of a row. For `n = 26` there are 676 looks for 351 letters. That is O(n²) time, and almost half of it writes nothing.

## Start each row at its own first letter

**The insight.** The crossed-out letters always come before the kept ones. So a row needs only its first letter, and the rest follow up to the `n`-th.

Call A position 0, so the `n`-th letter is at position `n - 1`. Row `i` holds `i` letters and ends there. So it starts at position `n - i`. For `n = 3`, row 2 starts at position 3 − 2 = 1, which is B.

The picture below makes the same rows. Each row jumps to its first letter and writes from there. Orange marks where each row starts, and the crossed-out cells are now letters we never look at.

<figure data-figure="start-at-first"></figure>

### Why it is correct

From position `n - i` to position `n - 1` there are exactly `i` letters. So each row has the right length and the right last letter. When `i` goes up by one, the start moves one letter to the left. That is the extra letter the question asks for.

The outer loop counts `i` from 1 to `n`, so the rows come out shortest first. For `n = 0` it never runs, and the list stays empty.

### The traps

**Starting every row at A.** That gives A, AB, ABC. The lengths are right, but the rows end at the wrong letter. The test `rows-2` catches it: the first row must be B, not A. With `n = 1` the mistake passes, because A is both the first and the last letter.

**Starting one letter off.** Starting at `n - i + 1` makes every row one letter short. On `rows-1` it returns an empty string instead of A.

### Cost

The rows hold 1 + 2 + … + `n` letters, which is `n * (n + 1) / 2`. We write each letter once, so the time is O(n²). The list we return holds them all, so the space is O(n²) too.

That is the same O(n²) as before, with about half the work when `n` is large. No method can grow more slowly, because the answer itself is that long.
