## Try every gap in turn

You are asked for a distance, but nothing in the list tells you what it is. You also can't try every choice of baskets, because there are far too many.

Sharing the shelf evenly looks like a shortcut. In the fourth example the baskets run from 1 to 10, and 3 balls leave 2 spaces. That is 4 each, rounded down. But the baskets are not where the even share needs them, and the answer is 3.

So turn the question round. Pick a gap, and ask whether all `m` balls fit with every two at least that far apart.

That is easy to check. Sort the baskets, and put the first ball in the leftmost one. Walk to the right, and put a ball in each basket that is far enough from the last ball. The picture below does this on a short shelf, first for gap 3, then for gap 2.

<figure data-figure="place-balls"></figure>

Taking the first basket that is far enough is always safe. Any later basket leaves less room for the balls still to come. So if this walk can't place `m` balls, nothing can.

Now try every gap, from 1 up to the distance between the first and last basket. Keep the widest that fits. The picture below runs this on the fourth example.

<figure data-figure="try-each"></figure>

This is correct, because no gap is skipped. But the baskets can be a billion apart, and each gap walks all of them. Call that distance D. The time is O(n log n + n × D), and the sorted copy and the balls take O(n) space.

## Binary search the gap, with a greedy check

Look at the row of gaps in the last picture. The green ones are together on the left, and the crossed ones on the right. That is no accident. Balls that are at least 3 apart are also at least 2 apart, so a gap that fits makes every narrower gap fit. A gap that is too wide makes every wider gap too wide.

So one try settles a whole side. Keep two gaps, `low` and `high`, with the answer always between them. Start `low` at 1, which always fits, and `high` at the distance between the first and last basket. Then try the middle gap, `mid`.

- If all `m` balls fit, no narrower gap can be the widest. Move `low` onto `mid`, which may be the answer.
- If they don't, `mid` and every wider gap are too wide. Move `high` to `mid - 1`.

Stop when `low` and `high` meet. Watch the crosses in the picture below: each try rules out many gaps that are never checked.

<figure data-figure="halve-gaps"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A gap is crossed out for one of two reasons. It is too wide, or a wider gap also fits. The widest gap that fits is neither, so it is never crossed out.

### Three traps

- **Baskets out of order.** The walk needs them from left to right. On `scattered-four`, the unsorted walk returns 7, but the answer is 14.
- **A strict comparison.** A basket exactly `mid` away is far enough. On `gap-exact`, asking for more than `mid` returns 7, but the answer is 8.
- **Rounding `mid` down.** When `low` and `high` are neighbours, `mid` is then `low`. If it fits, `low` moves onto itself and the loop never ends. On `two-bins` it sticks at 5 and 6. Round up instead.

### Cost

Sorting takes O(n log n). Each try walks at most n baskets and halves the range, so a range of a billion needs about 30 tries. That is O(n log n + n log D) time. The sorted copy and the balls take O(n) space.
