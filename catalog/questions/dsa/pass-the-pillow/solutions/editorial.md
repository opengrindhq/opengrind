## Walk the pillow one second at a time

Keep the current holder and a direction, starting at person 1 going forward. Each second, if the holder is at person `n`, switch to going backward. If the holder is at person 1, switch to going forward. Then move the pillow one step in the current direction.

Doing this for `time` seconds takes O(time) time and O(1) space. At the limits, `time` is at most 1000, so it is quick.

## Fold time into one trip

The pillow goes from person 1 to person `n` in `n - 1` seconds, and back to person 1 in another `n - 1` seconds. So the whole walk repeats every `2 * (n - 1)` seconds. Reduce `time` modulo that length to get `t`, the seconds into the current trip.

If `t` is at most `n - 1`, the pillow is on its way out and the holder is `1 + t`. Otherwise it is on its way back, and the holder is `1 + (2 * (n - 1) - t)`. Both cases are `1 + min(t, 2 * (n - 1) - t)`. This takes O(1) time and O(1) space.

On the second example, `n = 3` and `time = 6`. The trip length is 4, so `t = 6 mod 4 = 2`. The walk is 1, 2, 3, 2, 1, 2, 3, so after six seconds person 3 has the pillow. The formula gives `1 + min(2, 2) = 3`.
