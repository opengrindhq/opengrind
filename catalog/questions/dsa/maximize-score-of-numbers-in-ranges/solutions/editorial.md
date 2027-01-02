## Try every gap in turn

Each range has to give one number, and every choice affects the others. Move one pick away from its neighbour, and it gets closer to the next one.

An even share looks like a shortcut. In the fourth example the ranges run from 0 to 12, and 3 picks leave 2 spaces, so 6 each. But 6 is in none of the ranges, and the answer is 4. The even share is only a limit: no score can be larger.

So turn the question round. Name a gap, and ask whether every two picks can be at least that far apart.

That is easy to check. Sort the starts, and let the lowest range pick its first number. Then go through the ranges in order. Each one picks the lowest number it holds that is at least the gap past the last pick.

The picture below does this for four ranges that start at 1, 4, 4 and 9, each with `d = 2`. It checks gap 2, then gap 3.

<figure data-figure="place-picks"></figure>

The lowest pick is always safe, because a higher one only leaves less room for the ranges after it. So if this walk gets stuck, every other choice in this order does too.

Sorting loses nothing. Suppose the range with the lower start holds the higher pick. All ranges are equally wide, so the two ranges can swap picks and both still hold theirs.

Now check every gap, from 0 up to the even share, and keep the widest that fits. The picture below runs this on the fourth example.

<figure data-figure="try-each"></figure>

This is correct, because no gap is skipped. But two ranges alone can have an even share of 2 billion, and so 2 billion gaps to check. Call the even share W. The time is O(n log n + n × W), and the sorted copy and the picks take O(n) space.

## Binary search on the gap

Look at the row of gaps in the last picture. The green ones are together on the left, and the crossed ones on the right. That always happens. Picks that are at least 4 apart are also at least 3 apart, so a gap that fits makes every narrower gap fit. A gap that is too wide makes every wider gap too wide.

So one check settles a whole side. Keep two gaps, `low` and `high`, with the answer always between them. Start `low` at 0, which always fits, and `high` at the even share. Then check the gap in the middle.

- If every range gets a pick, no narrower gap can be the widest. Move `low` onto `gap`, which may be the answer.
- If a range gets stuck, this gap and every wider one are too wide. Move `high` to `gap - 1`.

Stop when `low` and `high` meet. Watch the crosses in the picture below: three checks settle all seven gaps.

<figure data-figure="halve-gaps"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A gap is crossed out for one of two reasons. It is too wide, or a wider gap also fits. The widest gap that fits is neither, so it is never crossed out.

### Four traps

- **Ranges out of order.** The walk needs the lowest start first. On `unsorted-trap`, the unsorted walk returns 0, but the answer is 9.
- **Picking before the range starts.** `last + gap` may be lower than the range's first number. On `late-cluster`, skipping that check returns 4, but the answer is 1.
- **Rounding the middle down.** When `low` and `high` are neighbours, the middle is then `low`. If it fits, `low` moves onto itself and the loop never ends. On `all-same-ranges` it sticks at 0 and 1. Round up instead.
- **32-bit sums.** On `largest-answer`, `low + high` passes 2^31, so C++ and Java need a 64-bit type.

### Cost

Sorting takes O(n log n). Each check walks at most n ranges and halves the gaps left, so 2 billion gaps need about 31 checks. That is O(n log n + n log W) time. The sorted copy and the picks take O(n) space.
