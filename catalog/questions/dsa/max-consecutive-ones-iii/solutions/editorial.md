## Try every starting point

You can turn only `k` zeros, and you don't know which ones join up the longest run.

So don't pick zeros. Pick a stretch, meaning some neighbouring elements, and count its zeros. If it holds at most `k`, turn them all and the stretch is all ones. If it holds more, no choice of turns can fix it. The question becomes: what is the longest stretch with at most `k` zeros?

The plain way tries every start. From each one, walk right and count zeros. Stop at the zero that makes `k + 1`. Every longer stretch from that start holds the same zeros, so it fails too.

The picture below walks the first example, with `k = 1`. The grid has a cell for every stretch: its row is the start, its column the end. Watch row 0: the walk stops at the second zero, and the rest of the row is crossed out.

<figure data-figure="every-start"></figure>

Each walk can run to the end of the list, so the time is O(n²). A list of 100,000 ones takes about 5 billion steps. The space is O(1).

The waste shows in the lower rows. The walk from 1 had already passed every box up to the last. The later walks count the same boxes again.

## Slide a window across the list

When a stretch gets one zero too many, we don't have to start again. Most of it may still be good.

Keep a window from `left` to `right`, and a count of the zeros in it. Move `right` one box at a time. While the count is above `k`, move `left` forward, lowering the count each time it passes a zero. This is a sliding window.

The picture below uses the same grid, but now each step settles a whole column: every stretch that ends at `right`. Watch the last step. `left` passes two ones before it reaches the zero that has to go.

<figure data-figure="window"></figure>

### Why nothing is missed

`left` moves past a start only when the stretch from there to `right` has too many zeros. Adding more boxes can't take a zero away, so that start is finished and `left` never needs to go back.

`left` stops as soon as the window fits. So the window is the longest good stretch that ends at `right`. The best stretch ends somewhere, and we measure the window at every end.

### When no turns are allowed

With `k = 0`, each zero must leave as soon as it comes in. `left` ends up one place past `right`, and the length is 0. The picture below shows it on the second example.

<figure data-figure="no-turns"></figure>

The code needs no special case. For `nums = [0]` it returns 0, which is right.

### The traps

**Starting again after the zero that broke the window.** On `[0, 1, 1, 1, 0, 1, 1]` with `k = 1`, this throws away the three ones before the second zero and returns 4. Keeping them gives 6.

**Turning the first `k` zeros.** On `[0, 1, 1, 1, 0, 0, 1, 1, 1, 1, 1]` with `k = 1`, turning the first zero leaves a longest run of 5. Turning the zero at index 5 gives 6.

### Cost

There is a loop inside a loop, but `left` only moves forward. Each element enters the window once and leaves it at most once. That is at most `2n` moves, so the time is O(n). Only a few numbers are kept, so the space is O(1).
