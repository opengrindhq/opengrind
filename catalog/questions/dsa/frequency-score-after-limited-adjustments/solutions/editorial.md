## Grow a group from every start

Two things are open: which elements should end up equal, and what value should they meet at?

Start with the second. Take one group of values, and pair them from the outside in. The picture below shows what each pair must pay, wherever the group meets.

<figure data-figure="meet-in-the-middle"></figure>

So a group is cheapest at its middle value, its median. With an even count there are two middle values, and both cost the same.

Now, which elements? Values that lie close together cost the least. Say a group skips a value that lies between its smallest and its largest. That value is no farther from the meeting point than one of the two ends. Swap that end for it, and the cost doesn't go up. So sort the values, and look only at groups of neighbours.

That gives a plain method. From every start, add the next value and add up the distances to the middle. Stop when the cost is over `k`. Stopping is safe, because a wider group never costs less: it holds the same values and one more.

The picture below runs this on the fourth example, where `k = 6`. The grid has a cell for every group: its row is the first place, its column the last.

<figure data-figure="every-group"></figure>

Every group is added up from nothing. There are about n²/2 groups, and each may hold up to `n` values, so the time is O(n³). The sorted copy takes O(n) space. With 100,000 values that is far too slow.

## Slide a window and cost it at its middle

The starts repeat work. In the picture, the group from place 0 is too dear once it reaches place 5. Every wider group from place 0 is too dear as well. So when the end moves on, place 0 never has to be tried again.

Keep one group, the values from `left` to `right`, and carry it along. Move `right` to the next value. While the cost is over `k`, drop the value at `left`. This is a sliding window.

Each step of the next picture costs one window. Watch the red cells: each one crosses out the rest of its row, and those windows are never worked out.

<figure data-figure="window"></figure>

One slow part is left: adding up the distances in each window. Split the cost in two. The values before the middle are raised by `target × before − low`, where `low` is what they add up to now. The values after it are lowered by `high − target × after`, where `high` is their sum.

Both sums come from running totals, called prefix sums. `prefix[i]` is the sum of the first `i` values. The sum of any stretch is then one total minus an earlier one.

<figure data-figure="cost-from-sums"></figure>

### Why nothing is missed

A value is dropped only when the window from it to `right` costs more than `k`. Every later window from it is wider, so it costs at least as much. That is why `left` never moves back.

Dropping stops as soon as the window fits. So for each `right` we measure the largest window that fits and ends there.

### The traps

**Meeting at the largest value.** It works when you may only add. Here you may also subtract, and the middle can be cheaper. On `[1, 2, 3]` with `k = 2`, this mistake returns 2, but the answer is 3.

<figure data-figure="largest-trap"></figure>

**Forgetting to sort.** The two sums need smaller values before the middle place. On `[9, 8, 7, 6, 5, 4, 3]` with `k = 4` they are larger. Both sums go below zero, and every window seems to fit. The code returns 7, but the answer is 4.

**Small integers.** The running totals can reach 100,000 × 1,000,000,000, or 10^14. In C++ and Java, use 64-bit integers for them and for the cost.

### Cost

Sorting takes O(n log n) time. After that, `right` and `left` each move at most `n` times, and each window's cost takes four lookups. So the walk is O(n), and the total is O(n log n). The sorted copy and the running totals take O(n) space.
