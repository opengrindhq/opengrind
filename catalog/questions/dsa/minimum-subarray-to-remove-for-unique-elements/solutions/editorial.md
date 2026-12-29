## Try every block to remove

Removing a block leaves two pieces: a front and a back. No value may repeat inside the front, inside the back, or across the two. We don't know how long either piece should be.

The simplest way is to try every cut. Keep the first `p` values in front, and let the back start at position `j`. The cut between them removes `j - p` values. Check that what stays has no repeat, and keep the smallest cut that passes.

The picture below runs this on the fourth example, `[5, 2, 8, 5, 6, 8]`. The grid has a cell for every cut, and each step fills one row.

<figure data-figure="every-cut"></figure>

It is correct, because no cut is skipped. But there are about n²/2 cuts, and checking one reads up to n values. That is O(n³) time, far too slow for 100,000 values. Each check also collects the values that stay, so it takes O(n) space.

Look at the finished grid. In each row that has a cut that works, the cuts fail up to some column and work from there on. That column never moves left as we go down. We only need to follow this edge.

## Sweep the front against the back

It is tempting to treat the two ends separately. Take the longest back with no repeat, grow the front until it repeats, and cut what lies between. The picture below shows what goes wrong. Watch the red values.

<figure data-figure="ends-alone"></figure>

Each end is clean alone, but the 5 and the 8 stay in both. So when the front takes a value, the back must start after the last copy of that value.

**The front never gives a value back, so a back start that is ruled out stays ruled out.** That means `j` only ever moves forward.

First, walk the list once and store the last position of each value in a hash map. Next, scan left from the end until a value repeats. That finds the longest clean back, and its start is the first `j`. Then grow the front one value at a time. If the value's last copy is at `j` or later, move `j` just past it. Otherwise `j` stays. Stop when the front would repeat a value.

The picture below runs this on the same example. Watch `j`: it moves only when the back holds a copy of `v`, the value just taken.

<figure data-figure="grow-front"></figure>

Two positions that both move forward like this are called two pointers. Brute force had 28 cuts to consider. Here four are measured, and the smallest removes the 8 and the 5.

### Why nothing is missed

Every cut that works keeps a front with no repeat, possibly empty. For each such front, we measure the earliest back start that works. A later start only removes more. So the smallest cut is always among those measured.

Two mistakes come close:

- **Checking each end only against itself.** On `cross-clash`, `[7, 4, 9, 7, 4, 6]`, the front `7, 4` and the back `9, 7, 4, 6` already touch, so this answers 0. But the 7 and the 4 each stay twice. The answer is 2.
- **Looking only at the newest value.** On `example-4`, the front takes the 2, whose last copy is at position 1. The front still holds a 5, so `j` must stay at 4. Going by the 2 alone puts `j` back on the second 5 and answers 1. The code keeps the furthest start needed so far in `required`.

If nothing repeats, the clean back starts at position 0. Then every cut measured is empty, and the answer is 0.

### Cost

Storing the last positions, scanning the back and growing the front each read a value at most once. Each hash map or set lookup takes constant time on average, so the total is O(n) time. The map and the sets hold up to n values, so it is O(n) space.
