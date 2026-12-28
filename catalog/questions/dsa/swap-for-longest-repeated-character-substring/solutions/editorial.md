## Try every swap

A swap can take a letter from anywhere in the text. Looking at one run of letters doesn't tell you which swap helps it most.

The plain way is to try them all. Swap two positions, measure the longest run of one letter, then swap back. Also measure the text as it is, since no swap may help.

The picture below does this on `aabaab`. The grid has a cell for every pair of positions, and each step fills one row. Watch which swaps turn green.

<figure data-figure="every-swap"></figure>

This is correct, because no swap is skipped. But `n` letters give about `n²/2` swaps, and measuring each one reads all `n` letters. That is O(n³) time, far too slow for 20,000 letters. The working copy of the text takes O(n) space.

Most of the grid is wasted. Both green swaps do the same thing: they put an `a` between the two pairs of `a`s.

## Slide a window for each letter

So don't choose a swap. Choose a letter, say `a`, and look for a stretch of neighbouring positions that is all `a` except for one gap. A gap is any other letter. One swap can fill one gap, so a stretch with two gaps is no use.

But the `a` that fills the gap has to come from somewhere. The picture below shows what happens when no spare is left outside the stretch.

<figure data-figure="spare"></figure>

That gives the rule. A stretch with at most one gap is worth its size, but never more than the number of copies of the letter in the whole text:

`length = min(size, copies)`

Now find the longest such stretch for each letter. Keep a window from `left` to `right`, and move `right` one box at a time. When a second gap comes in, move `left` just past the older one. This is a sliding window.

The picture below runs it on the same text, first for `a`, then for `b`. Watch the two bars when the window reaches five boxes: the text has only four `a`s.

<figure data-figure="window"></figure>

### Why nothing is missed

`left` passes a start only when the stretch from there to `right` holds two gaps. Adding more letters never removes a gap, so that start is finished.

`left` stops as soon as one gap remains. So at each `right`, the window is the longest stretch that fits and ends there. The best run ends somewhere and is made of some letter, and we try every end for every letter.

The rule never promises too much either. If the window has a gap and its size is within the copies, at least one copy is outside, ready to fill the gap. If it is over, the window holds every copy, and one from its edge can fill the gap.

### The traps

Leaving out the limit is the common one. On `bbbcbb` the window covers all six boxes, but there are only five `b`s. The answer is 5, not 6.

The other is measuring too early. On `xxyxxzxx`, measuring before `left` has moved counts a window with two gaps. It returns 6, and the answer is 5.

### Cost

For one letter, `left` and `right` only move forward, so that pass takes at most `2n` moves. There are at most 26 letters, so the time is O(26 n), which is O(n). The counts of 26 letters and a few numbers take O(1) space.
