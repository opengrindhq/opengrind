## Try every target and walk left

You want many copies of one value, but two things are open: which value to aim for, and which elements to raise to it.

Call the value you aim for the target. The target can always be a value already in the list. Say a group ends up equal at some height. Its tallest element was at that height or below. Stopping at that tallest element costs no more steps.

For one target, the cheapest elements to raise are the ones just below it. So sort the values. Now the best group for a target is the target and its nearest neighbours on the left.

That gives a plain method. Take each value as the target and walk left. Each value adds its gap to the cost. Stop when the cost is over `k`.

The picture below runs this on the fourth example, `k = 5`. The blue above a column is what must be added to it. The grid has a cell for every group: its row is the smallest value's place, its column the target's.

<figure data-figure="every-target"></figure>

Each walk can reach the start of the list, so the time is O(n²). With 100,000 equal values that is about 5 billion steps. The sorted copy takes O(n) space.

## Slide a window over the sorted values

The walks repeat work. In the picture, the target at place 3 can't afford the value at place 0. The next target is at least as tall, so it can't afford that group either. Yet its walk starts from nothing and finds the same limit again.

So keep one group and carry it from target to target. The group is a window, the values from `left` to `right`. Move `right` to the next target. While the cost is over `k`, drop the value at `left`. This is a sliding window.

The cost needs no walk. If every value in the window becomes the target, they add up to `target × size`. They add up to `total` now. The difference is the number of steps: `target × size − total`.

Each step of the next picture works out one cost. Watch the first red cell: it crosses out the rest of its row, and those groups are never worked out.

<figure data-figure="window"></figure>

### Why nothing is missed

A value is dropped only when the group from it to the target costs more than `k`. Later targets are at least as tall, and their groups hold more values. So a group from that place never fits again, and `left` never moves back.

Dropping stops as soon as the window fits. So the window is the largest group that fits for its target, and we measure one for every target.

### The traps

**Forgetting to sort.** The cost sum is right only when the target is the tallest value in the window. The picture below skips the sort on `[30, 10, 20]` with `k = 15`. The sum counts the 30 as steps gained, and the code returns 3. The answer is 2.

<figure data-figure="not-sorted"></figure>

**Dropping at exactly `k`.** You may spend the whole budget. On `[2, 4, 6]` with `k = 6`, raising all three to 6 costs exactly 6, so the answer is 3. Dropping when the cost equals `k` gives 2.

**Small integers.** `target × size` can reach 100,000 × 100,000, or 10 billion. In C++ and Java, use a 64-bit integer.

### Cost

Sorting takes O(n log n) time. After that, each value enters the window once and leaves at most once, so the walk is O(n). The total is O(n log n). The sorted copy takes O(n) space, and the window itself only a few numbers.
