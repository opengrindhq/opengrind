## Scan to the right for each value

The larger value may be right next door, or far down the list, or missing. From one value alone we can't tell how far to look.

The simplest way is to go and look. For each value in `nums1`, find its place in `nums2`. Then check the values to its right in order, and stop at the first larger one. If the list ends first, the answer is `-1`.

The picture below does this on the fourth example. Its grid has a row for each value of `nums2`. Only the rows that `nums1` asks about get filled.

<figure data-figure="scan-each"></figure>

This is correct, because it stops at the first larger value and misses none before it. But notice column 6. The values 3 and 1 both look ahead and find the same 6, each on its own.

Say `nums1` has `n` values and `nums2` has `m`. Finding a value and looking right can cover all of `nums2`, so this is O(n · m) time. With 1,000 values in each list that is about a million steps, which is fast enough. Beyond the list of answers, it needs O(1) space. Longer lists need a better way.

## One pass with a monotonic stack

Turn the question round. Don't make each value look ahead. Walk `nums2` once, and let each value we read answer the earlier values that are still waiting for it.

Which ones does it answer? **If a value is still waiting, nothing read after it was larger. So the waiting values fall from oldest to newest, and the newest is the smallest.**

So a new value checks the newest waiting value first. If that one is smaller, it has its answer, and we check the next. If it is larger, every older one is larger still, and we stop. Then the new value starts to wait too.

We only add and remove at the newest end, so the waiting values are a stack. Its values always fall from bottom to top, so it is called a monotonic stack.

The answers go into a map, from a value to its next larger value. No value repeats in `nums2`, so each key means one place. At the end, `nums1` only reads the map. A value that isn't in it gets `-1`.

In the picture below, watch 6 arrive. It answers 1, then 3, and stops at 8.

<figure data-figure="waiting-stack"></figure>

### Why nothing is missed

A value comes off the stack at the first larger value, because any earlier one would have taken it off already. A value left at the end never met a larger one, so its `-1` is right.

The last picture runs the same code beside the grid of looks. A cross is a look we skip, for one of two reasons. Its row already has an answer, or the value on top of the stack was larger than the one just read.

<figure data-figure="skipped-looks"></figure>

Two slips break this:

- **Taking off only one value.** With `if` in place of `while`, `nums2 = [3, 1, 2, 5]` lets 5 answer 2 and leaves 3 waiting. The 3 gets -1, but its answer is 5.
- **Looking on both sides.** In `nums2 = [4, 9, 2, 6]`, the first value larger than 2 is 4, but it stands to the left. The answer is 6.

### Cost

One value may take many others off, so the loop inside a loop looks slow. But each value goes on the stack once and comes off at most once. Each value read also makes at most one check that fails. So the walk is O(m) time. Reading the answers adds O(n), which makes O(n + m).

Every value of `nums2` ends up in the map or on the stack, so it is O(m) space.
