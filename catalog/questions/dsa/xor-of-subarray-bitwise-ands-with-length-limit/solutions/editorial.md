## Check every subarray

One AND is easy. The trouble is how many subarrays there are.

Two operations matter here, and both work on binary digits. AND, written `&`, gives a 1 in a place only if every number has a 1 there. XOR, written `^`, flips the result in each place where the new number has a 1.

The simplest way is to fix a start and add one element at a time, up to `k` of them. Keep the AND as the subarray grows, and XOR it into the result each time.

The picture below runs this on the first example, `nums = [6, 7, 5, 3]` with `k = 2`. A blue cell means that subarray's AND has a 1 in that place. The bottom row is the result, with its 1s in orange. Watch blue cells flip it.

<figure data-figure="every-window"></figure>

It is correct, because no subarray is skipped. But 100,000 numbers with a large `k` make up to 5 billion subarrays. That is O(n × k) time and O(1) space, which is too slow. We need the XOR without visiting the subarrays.

## Count the ones in each column

We filled the table by rows. Read it by columns instead.

Each 1 in a column flips one digit of the answer. Two flips cancel. So an odd number of 1s leaves a 1, and an even number leaves a 0. The picture below settles the answer one column at a time.

<figure data-figure="odd-columns"></figure>

So we need only how many ANDs have a 1 in each place. And we can count them without finding any AND.

Take one column of `nums` and stop at a number that has a 1 there. Which subarrays ending here keep that 1? Only those whose numbers all have a 1 in this column. So their start must lie in the unbroken run of 1s that ends here.

If the run is `run` long, there are `run` such starts. The limit allows only the nearest `k` of them. So `min(run, k)` subarrays count. When the number has a 0, none count, and the run goes back to 0.

The picture below does this on the same list. Each step stops at a 1 and tints the subarrays it counts green. A crossed-out 1 is in the run but too far back to start from. At the end, the blue cells are the same ones the brute force found.

<figure data-figure="count-runs"></figure>

In code, `(x >> bit) & 1` moves one digit of `x` to the end and reads it. `result |= 1 << bit` writes a 1 in that place of the result.

### Why it is correct

Every subarray ends at exactly one position, so counting by its end counts it once. The places never affect each other, because AND and XOR have no carry. So each digit of the answer can be settled alone.

### Mistakes to avoid

Forgetting the limit adds `run` instead of `min(run, k)`. On `[6, 6, 6, 1]` with `k = 2`, that returns 1, but the answer is 7. The test `cap-trap` catches it.

Looking at too few places loses the high digits. A value of 10^9 needs 30 binary digits. With only 29 places, the test `one-value` returns 463129088 instead of 1000000000.

### Cost

There are 30 places, and each takes one pass over the list. That is 30 × n steps, whatever `k` is. The 30 doesn't grow with the list, so this is O(n) time. Only a few counters are kept, so it is O(1) space.
