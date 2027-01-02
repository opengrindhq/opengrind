## Try every start

The letters themselves don't matter here. Only the flags do: how many normal characters does a stretch hold? The hard part is that the best stretch can start and end anywhere.

The plain way tries every start. From each one, walk right and count the normal characters. Stop at the one that makes the count more than `k`. Every longer stretch from that start holds the same normal characters, so it fails too.

The picture below walks the first example, with `k = 2`. The grid has a cell for every stretch: its row is the start, its column the end. Watch row 0: the walk stops at the third normal character, and the rest of the row is crossed out.

<figure data-figure="every-start"></figure>

No stretch that fits is skipped, so the answer is right. But each walk can run to the end of the string, so the time is O(n²). If all 100,000 characters fit, that is about 5 billion steps. The space is O(1).

The waste shows in the lower rows. The walk from 1 already passed every character up to the last. The later walks count the same ones again.

## Slide and count the normal characters

When a stretch gets one normal character too many, we don't have to start again. Most of it may still be good.

Keep a window: the stretch from `left` to `right`, with a count of its normal characters. Move `right` one character at a time. While the count is above `k`, move `left` forward, and lower the count when it passes a normal one. This is a sliding window.

The picture below uses the same grid, but now each step settles a whole column: every stretch that ends at `right`. Watch the last step. `left` passes a special character before it reaches the normal one that has to go.

<figure data-figure="window"></figure>

### Why nothing is missed

`left` passes a start only when the stretch from there to `right` holds too many normal characters. Adding more characters can't lower that count. So that start is finished, and `left` never needs to go back.

`left` stops as soon as the window fits. So the window is the longest good stretch that ends at `right`. The best stretch ends somewhere, and we measure the window at every end.

### When no normal character is allowed

With `k = 0`, a normal character must leave as soon as it comes in. `left` ends up one place past `right`, and the length is 0. The picture below shows it on the second example.

<figure data-figure="none-allowed"></figure>

The code needs no special case. If every character is normal, every window ends up empty and the answer is 0.

### The traps

**Starting again after the character that broke the window.** Take `k = 1` and seven characters where only positions 0 and 4 are normal. Starting again after position 4 throws away the three special characters before it, and gives 4. Keeping them gives 6.

**Lowering the count for every character dropped.** Only a normal one changes the count. On `is_normal = [true, false, true, false, true, false]` with `k = 1`, that mistake returns 4, but the answer is 3.

### Cost

There is a loop inside a loop, but `left` only moves forward. Each character enters the window once and leaves it at most once. That is at most `2n` moves, so the time is O(n). Only a few numbers are kept, so the space is O(1).
