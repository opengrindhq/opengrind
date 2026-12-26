## Scan right from every start

Any element can be removed, so there are far too many sets of removals to try. Think about what stays instead.

Only two of the kept values decide the range: the smallest and the largest. Any value between them can stay too, because it changes neither end. Removing it would be a waste.

The picture below keeps -2 and 8 from `[-2, 14, 3, 3, 8, -7, 20]`, with `k = 10`. Both 3s stay for free. Sorting puts all four side by side.

<figure data-figure="between"></figure>

We say values fit when their range is at most `k`. So a best set to keep is a run of neighbours in sorted order. The answer is `n` minus the length of the longest run that fits.

Every run starts at some value, its smallest. Take each value in turn as the start and walk right. Stop at the first value more than `k` above the start. The picture below does this, one start at a time.

<figure data-figure="every-start"></figure>

Each walk can reach the end of the list, so the time is O(n²). With 100,000 equal values that is about 5 billion checks. The sorted copy takes O(n) space.

## Sort, then carry one run along

The walks repeat work. The walk from -7 passed -2, 3 and 3. The walk from -2 checked those three again.

There was no need. The next start is never lower than the last one. **So a value that was at most `k` above the last start is at most `k` above the next one too.** The end of the run never moves back.

Keep `left` at the start and `right` one place past the end of the run. For each `left`, move `right` forward while its value is at most `k` above the start. The run holds `right - left` values. This technique is called a sliding window.

The picture below runs it on the same list. Watch the grey cells: they carry over without a check.

<figure data-figure="slide"></figure>

Scanning from every start made 23 checks here. Carrying the run makes 12.

### Why nothing is missed

Every value gets its turn as the start. Everything before `right` fits. If there is a value at `right`, it is too high, and later values are at least as high. So each run is the longest one for its start, and the longest of those is the best there is.

### The traps

**Always removing the largest value.** Sometimes the smallest is the one out of place. On `[0, 10, 11, 12, 13]` with `k = 3`, this code removes four values. Removing the 0 alone is enough.

<figure data-figure="remove-largest"></figure>

**Forgetting to sort.** Values that fit together can sit far apart in the array. On `[1, 10, 2, 3]` with `k = 2`, the longest run in the order given is `2, 3`, so the code returns 2. The answer is 1: keep 1, 2 and 3.

**Refusing a range of exactly `k`.** The rule says at most `k`. On `[1, 3]` with `k = 2`, a strict check returns 1, but nothing needs to go. This matters most when `k = 0`. Then the best run is the most copies of one value, and every copy counts.

### Cost

Sorting takes O(n log n) time. After that, `left` and `right` each move forward at most `n` times, so the pass is O(n). The total is O(n log n). The sorted copy takes O(n) space.
