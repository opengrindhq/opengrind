## Add one ring of trees at a time

The garden never ends, and a target of 10^15 apples needs a plot with billions of trees. We need a quicker count than one tree at a time.

First, which plots matter? A plot of side 3 reaches 1.5 steps from the middle. It holds the same trees as a plot of side 2, with a longer border. So the answer always has an even side. Call half of it the half-width, `r`. The side is `2r` and the perimeter is `8r`.

Going from half-width `r - 1` to `r` adds one square ring of trees. The picture below counts the apples on ring 2.

<figure data-figure="one-ring"></figure>

The same count works for any ring. A side has `2r` trees, each `r` steps out, which gives `2r²` apples. The steps along the side are 1 to `r - 1` on one half, 0 in the middle, and 1 to `r` on the other. They add up to `r²`. So a side holds `3r²` apples, and the ring holds `12r²`.

Now grow the plot ring by ring, and stop at the first total that reaches the target. The picture below does it for 61 apples. Watch the second ring: the total stops one short.

<figure data-figure="add-rings"></figure>

This is correct, because every smaller plot was checked first.

### Cost

The total grows like `4r³`, so the walk takes about as many steps as the cube root of the target. That is O(∛N) time, where N is `needed_apples`, and O(1) space. For 10^15 apples it is 62,996 steps. That is quick, but we can do it in 17.

## Binary search on the half-width

A bigger plot holds more apples. So if one plot is enough, every bigger plot is enough too.

To use that, we need the apples in any plot without adding its rings. The rings hold `12 × (1² + 2² + ... + r²)` in all. The sum of the first `r` squares is `r(r + 1)(2r + 1) / 6`. So a plot of half-width `r` holds `2r(r + 1)(2r + 1)` apples.

The picture below draws that count for five plots of the third example, which needs 500 apples. Watch where the columns first pass the top of the orange band.

<figure data-figure="one-split"></figure>

We want the first green column. Keep two half-widths, `low` and `high`, with the answer always between them. Then try the middle one, `mid`.

- If `mid` holds enough, no larger plot is the smallest. Move `high` onto `mid`, which may be the answer.
- If `mid` holds too few, so does every smaller plot. Move `low` to `mid + 1`.

Stop when `low` and `high` meet. Halving a range of possible answers like this is called binary search on the answer.

Start with `low` at 1 and `high` at 100,000. That plot holds about 4 × 10^15 apples, more than any target allowed.

### A trap

"At least" includes an exact match. In `exact-sixty`, a side of 4 holds exactly 60 apples, so the answer is 16. A check with `>` instead of `>=` goes on to 24.

### Cost

Each try is one formula. A range of 100,000 half-widths needs at most 17 tries. That is O(log N) time, since the half-width is never more than about the cube root of N. Space is O(1). The counts pass 32 bits, so use 64-bit integers.

## Find the top of the range by doubling

The top of 100,000 came from the largest target allowed. Without a limit, we can find a top ourselves. Try half-widths 1, 2, 4, 8 and so on, until one is enough.

The picture below does this for the fourth example, which needs 5,000 apples.

<figure data-figure="double-up"></figure>

Only 9 to 16 are left. Now halve that range as before.

<figure data-figure="halve-plots"></figure>

### Why nothing is missed

A half-width is crossed out for one of two reasons. Its plot is too small, or a smaller plot is also enough. The answer is neither, so it stays. `mid` is always below `high`, so each try shrinks the range until one half-width is left.

### Cost

Doubling takes about log₂ of the answer in steps, and halving takes no more than that. So this is also O(log N) time and O(1) space.
