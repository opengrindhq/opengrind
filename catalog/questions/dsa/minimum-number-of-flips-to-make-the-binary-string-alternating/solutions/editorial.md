## Try every rotation

Rotating is free, so the string can start at any of its characters. We don't know which start leaves the fewest flips.

First, forget rotation. Only two strings of length `n` alternate: `0101…`, which starts with 0, and `1010…`, which starts with 1. The flips needed to reach one of them are the places where our string differs from it.

So take each rotation, count the differences from both strings, and keep the smallest count.

The picture below does this for `s = "00011"`. Red cells are flips. Watch the two rows of targets: in every column, exactly one of them is red.

<figure data-figure="every-rotation"></figure>

That is no accident. The two targets are opposite in every place, so each character matches one and differs from the other. **If a rotation differs from one target in `c` places, it differs from the other in `n - c`.** One count gives both.

This is correct, because every rotation meets both targets. But each of the `n` rotations is built and read in full. That is O(n²) time and O(n) space for the rotated copy. At 100,000 characters it is 10 billion comparisons, which is too slow.

## Slide a window over the doubled string

Look at the grid above again. Each rotation has the same characters as the one before, except that one left the front and joined the end.

Write `s` twice in a row, and every rotation is `n` characters side by side in it. Moving to the next rotation moves this stretch one place right. That is a sliding window of fixed size.

Now write one long pattern `0101…` under the doubled string, and never move it. A character differs from the pattern or it doesn't, whichever window it is in. So when the window moves, only two characters can change the count: the one that enters and the one that leaves.

The picture below runs this on the same string. Watch the red cells inside the bracket.

<figure data-figure="slide"></figure>

The answer comes from the window `10001`. It has 4 red cells out of 5, so it is one flip from the opposite pattern, `10101`.

### Why nothing is missed

Every rotation is one of the windows. A window that starts at an odd position sees the pattern begin with 1, not 0. That does no harm: the count is then for `1010…`, and `n` minus the count is for `0101…`. Both targets are checked either way.

### The traps

**Keeping only the count.** A high count is good news for the opposite pattern. On `"10"` the count is 2 in every window, but the string already alternates, so the answer is 0.

**Not rotating.** On `"0010110"`, the string as given needs 3 flips. A rotation needs only 1.

Rotation helps only when `n` is odd. With an even length, rotating `0101` gives `1010`, so the two targets just swap places and the best count stays the same. In the first example, `1001`, every rotation needs 2 flips. The code doesn't need to treat this case apart.

### Cost

The window's end takes `2n` steps, and each does constant work, so the time is O(n). The doubled string is never built: position `k` in it is `s[k % n]`. Only a few numbers are kept, so the space is O(1).
