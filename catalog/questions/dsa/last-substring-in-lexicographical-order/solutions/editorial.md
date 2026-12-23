## Compare every substring

The answer starts with the largest letter, but that letter can appear many times. Which copy wins depends on what follows it.

The simplest way is to try every piece: pick a start, pick an end, and keep the piece that sorts last. The picture below runs this on `aaccbc`, one start at a time. Watch where the best piece of each row ends.

<figure data-figure="every-piece"></figure>

A string of `n` letters has about n² / 2 pieces, and comparing two can read up to `n` letters. That is O(n³) time. The best piece takes O(n) space.

The picture also shows a way to save work. In every row, the winner runs to the end of the string.

## Keep the best tail

Call the piece from a start to the end of the string a **tail**; it is also called a suffix. Any other piece from that start is only the beginning of the tail, so it sorts earlier. Only the `n` tails can be the answer.

So walk the starts from left to right and keep the best tail so far. In the picture below, the tails are pushed to the left so their letters line up.

<figure data-figure="best-tail"></figure>

This is correct because each tail meets the best of those before it. But two tails can share a long beginning. On a string of one repeated letter, every comparison reads to the end. That is O(n²) time, and O(n) space for the copies.

Each comparison also forgets what it read. The next one starts again from the first letter.

## Race two starts

When two tails differ after a long match, that one mismatch rules out many starts, not just one.

Say start `i` is the best so far and start `j` is the challenger. Their first `k` letters match, and then `i` has the smaller letter. Start `i` loses. Now move both starts one letter to the right. They still match for `k - 1` letters and then meet the same two letters. So start `i + 1` loses to start `j + 1`. The same holds for every start up to the losing letter itself.

So `i` can jump past that letter. When the challenger has the smaller letter, `j` jumps in the same way. This is two pointers that only move forward.

The picture below runs the race. At a mismatch after one equal letter, one comparison crosses out two rows: the loser, and the start that sits on the losing letter. After `k` equal letters it would be `k + 1` rows.

<figure data-figure="race"></figure>

### Why nothing is missed

A start is crossed out only when some other tail sorts after it. So the last tail in dictionary order is never crossed out.

The race ends when the challenger's row runs out of letters. Then `j`'s tail is only the beginning of `i`'s, so it sorts earlier. Every start after `j` loses the same way, and `i` is the only one left.

After a long match, `i` can jump past `j`, as it does in the picture. Then `j` stands on a start that is already out. Comparing it is wasted work at worst, never harm. It may lose and catch up, or beat the new `i`, which only shows that `i` is out too. If both land on the same start, `j` moves on by one.

The jump must go past the losing letter, not onto it. On `bababb`, a jump one place short never ends: the two starts repeat the same comparisons forever.

Two shortcuts fail as well. Starting at the first copy of the largest letter gives `babb` on `babb`, where the answer is `bb`. Starting at the last copy gives `b` on `bbab`, where the answer is `bbab`.

### Cost

A mismatch after `k` matches moves a pointer forward by at least `k + 1`. So the letters compared add up to no more than the distance the two pointers travel, plus one last match. That is O(n) time.

The race itself stores three numbers. The returned string takes O(n) space.
