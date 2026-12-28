## Walk out from every start

Two equal numbers may be far apart, and one bigger number between them spoils the pair. From the two ends alone, we can't tell.

The simplest way is to check every subarray. Fix a start and move the end to the right, one position at a time. Keep the largest value passed so far. The subarray counts when both ends equal that value.

The picture below does this on the second example. Each cell of the grid is one subarray, and each step fills one.

<figure data-figure="every-subarray"></figure>

This is correct, because no subarray is skipped. But 100,000 numbers have about 5 billion subarrays. That is O(n²) time, which is too slow. It keeps only a few numbers, so it is O(1) space.

Look at the start with value 2. Once a 6 came in, no longer subarray from there could count. We still checked them.

## Scan once with a stack of values and their counts

Turn the question around. Fix the right end, and ask which starts count. The element alone always does. Any other start must hold the same value, with nothing bigger in between.

So as we scan, we only need the earlier numbers that are still in view. **Once a bigger number arrives, every smaller one before it is blocked for good.** Any later end would have that bigger number inside.

What stays in view never rises from left to right. We add and remove only at the right end, so a stack fits. Equal values share one entry: the value and how many copies it has. Values fall from bottom to top, so this is called a monotonic stack.

Each new number `x` does this:

1. While the value on top is smaller than `x`, take it off.
2. If the value on top equals `x`, add its copies to the total, then raise its copies by one. Otherwise put `x` on top with one copy.
3. Add one to the total for `x` alone.

In the picture below, watch the last 4. It takes the 3 off and finds two earlier 4s under it.

<figure data-figure="copies-in-view"></figure>

### Why the count is right

After step 1, nothing on the stack is smaller than `x`. If the top equals `x`, all its copies have nothing bigger after them, so each one is a start that counts. An equal number that was taken off has a bigger number after it, so it can't be a start. If the top is bigger, it blocks everything before it.

The last picture runs the same scan beside the grid of subarrays. One step settles a whole column, because a count stands for many green cells.

<figure data-figure="settled-columns"></figure>

Three slips break this:

- **Pairing only with the nearest copy.** On `[5, 5, 5]` that gives 5. The first and last 5 also pair, so the answer is 6.
- **Taking equal values off too.** The earlier copies are lost. On `[4, 4, 4, 4]` that gives 4, but the answer is 10.
- **Keeping the total in 32 bits.** With 100,000 equal numbers, all 5,000,050,000 subarrays count.

### Cost

One number may take many entries off, so the loop inside a loop looks slow. But each number adds at most one entry, and an entry comes off at most once. So the whole scan is O(n) time.

If the numbers keep falling, nothing comes off, so the stack takes O(n) space.
