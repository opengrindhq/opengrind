## Try every power in turn

You have to choose a power and the spots for the bombs, and each depends on the other.

Cutting the line at its widest gaps looks like a shortcut. In the fourth example, two of the three gaps are 3 wide. Cut at the first, and one bomb is left to cover 4 to 9. That needs power 3, but the answer is 2.

So fix one of the two choices. Pick a power `r`, and ask how few bombs hit everyone.

Sort the enemies and look at the leftmost one. Some bomb must hit it. That bomb can stand at most `r` to its right, or it misses. Standing exactly there is the best choice: any spot further left reaches less far. The blast then ends `2 × r` past the enemy. Skip everyone it hits, and do the same for the next enemy still standing.

Now try every power from 0 up, and stop at the first that needs at most `k` bombs. The picture below does this on the fourth example, one bomb at a time.

<figure data-figure="each-power"></figure>

This is correct, because every smaller power was tried and failed. But the answer can be about half a billion, and each power walks all the enemies. Call the answer R. The time is O(n log n + n × R), and the sorted copy takes O(n) space.

## Binary search the power, with a greedy check

Suppose some power works. Keep the bombs where they are and make them bigger. They still hit the same enemies, so every bigger power works too. In the same way, if a power is too small, every smaller one is too.

So one try settles a whole side. Keep two powers, `lo` and `hi`, with the answer always between them. Start `lo` at 0. Start `hi` at the distance from the first enemy to the last, where one bomb is enough. Then try the middle power, `mid`.

- If it needs at most `k` bombs, no bigger power can be the smallest. Move `hi` onto `mid`, which may be the answer.
- If it needs more, `mid` and every smaller power are too small. Move `lo` to `mid + 1`.

Stop when `lo` and `hi` meet. Watch the crosses in the picture below: most powers are ruled out without being tried.

<figure data-figure="halve-powers"></figure>

Halving a range of possible answers like this is called binary search on the answer. The walk that checks one power is a greedy check: it takes the best spot for each bomb and never goes back.

### Why nothing is missed

A power is crossed out for one of two reasons. It is too small, or a smaller power also works. The smallest power that works is neither, so it is never crossed out.

### Where a bomb may stand

The usual slip is to stand each bomb on the leftmost enemy. The left half of its blast then hits nobody new. The picture below runs that version on `enemy-center-trap`. It returns 3, but the answer is 2.

<figure data-figure="on-the-enemy"></figure>

Three smaller slips fail as well:

- **Enemies out of order.** The walk needs them from left to right. On `falling-row`, the unsorted walk returns 0, but the answer is 2.
- **Asking for exactly `k` bombs.** Using fewer is allowed. On `example-2`, that check returns 8, but the answer is 0.
- **Moving `hi` to `mid - 1`.** When `mid` works, it may be the answer. On `example-3`, this returns 9, but the answer is 10.

### Cost

Sorting takes O(n log n). Each try walks the n enemies once and halves the range. Call the distance from the first enemy to the last C. A range of a billion needs about 30 tries, so the time is O(n log n + n log C). The sorted copy and the bombs take O(n) space.
