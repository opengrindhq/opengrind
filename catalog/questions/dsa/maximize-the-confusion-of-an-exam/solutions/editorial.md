## Check every stretch from every start

You may change only `k` answers. You don't know which ones, or whether the best run will be `T`s or `F`s.

So don't pick answers. Pick a stretch, meaning some answers in a row, and ask what it costs. Making it all `T` changes its `F`s. Making it all `F` changes its `T`s. The cheaper choice changes the letter there is less of, so the cost is the smaller of the two counts. The stretch fits if that is at most `k`.

The plain way tries every start. From each one, walk right and count both letters. Stop when both counts are above `k`. A longer stretch from that start has at least as many of each, so it fails too.

The picture below runs this on the fourth example, `TTFTFFFT` with `k = 1`. The grid has a cell for every stretch: its row is the start, its column the end. Watch row 0: `TTFTF` has three `T`s and two `F`s, so either choice takes too many changes. The rest of the row is crossed out.

<figure data-figure="every-start"></figure>

Each walk can run to the end of the key, so the time is O(n²). On 50,000 answers that all match, it is about 1.25 billion steps. The space is O(1).

The waste shows in the lower rows. The later walks count letters that earlier walks already counted.

## Slide a window over the answers

When a stretch fails, we don't have to start again. Most of it may still be good.

Keep a window from `left` to `right`, with a count of each letter inside. Move `right` one letter at a time. While both counts are above `k`, drop the letter at `left`, lower its count, and move `left` forward. Then measure the window. This is a sliding window.

The picture below uses the same grid, but now each step settles a whole column: every stretch that ends at `right`. Watch the counts too. The tinted letter is the one to change. It starts as `F` and becomes `T`, and the code never has to choose.

<figure data-figure="window"></figure>

### Why nothing is missed

`left` moves past a start only when the stretch from there to `right` has too many of both letters. Adding more answers can't take any away. So that start is finished, and `left` never needs to go back.

`left` stops as soon as the window fits. So the window is the longest stretch that ends at `right` and fits. The best stretch ends somewhere, and we measure the window at every end.

### The traps

**Only turning `F` into `T`.** On `TFFFFT` with `k = 1`, this finds a run of 2. Changing one `T` instead gives five `F`s.

**Starting again at the letter that broke the window.** On `FTTFFTTTFF` with `k = 2`, this returns 5. The answer is 7: `TTFFTTT` starts inside the window that was thrown away.

**Measuring before the window fits.** The length must be taken after `left` has moved. Taken before, the fourth example returns 6, a stretch that needs two changes.

### Cost

There is a loop inside a loop, but `left` only moves forward. Each answer enters the window once and leaves it at most once. That is at most `2n` moves, so the time is O(n). Two counts and a few numbers are kept, so the space is O(1).
