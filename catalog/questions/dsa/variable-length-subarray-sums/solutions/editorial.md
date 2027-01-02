## Add up once, then subtract

Every position has its own window, and the windows overlap. Each one looks like a fresh sum to add up, and most of that adding has been done before.

The direct way does it anyway. For each position `i`, find the start, `max(0, i - nums[i])`. Add the values from there to `i`, then add that window sum to the total.

The picture below shows the windows of the first example, `nums = [1, 2, 1, 3]`. Each row is one window, and each blue cell is one value to add. Look down the first column at the end: the same value was added three times.

<figure data-figure="windows"></figure>

This is correct, but a window can be as long as the list. That makes the time O(n²). For 100 positions it is about 5,000 additions at most, which is quick. On a much longer list it would not be.

### Store each sum once

A window can start anywhere, so we can't know in advance which ones we'll need. But every window is what's left when you take a front part of the list away from a longer front part. There are only `n + 1` front parts, counting the empty one.

So work out the sum of each front part first. Let `prefix[j]` be the sum of the first `j` values, the ones before position `j`. Then `prefix[0]` is 0, since nothing comes before position 0. Each later entry is the one before it plus one more value.

The picture below fills `prefix` in one pass.

<figure data-figure="build"></figure>

Now each window needs one subtraction:

`window_sum = prefix[i + 1] - prefix[start]`

Watch position 2 in the picture below. Its window doesn't reach the front, so the orange value has to be taken away.

<figure data-figure="subtract"></figure>

These stored sums are called prefix sums.

### Why it is right

`prefix[i + 1]` holds every value up to and including position `i`. `prefix[start]` holds every value before the window. Values before the window are in both, so they cancel. Values in the window are only in the first, so they stay. Values after `i` are in neither.

A window that runs out of list starts at position 0. There it takes away `prefix[0]`, which is 0, so it needs no special case.

### Four slips

**Starting one step late.** A window that reaches back `nums[i]` steps holds `nums[i] + 1` values, because position `i` is in it too. The picture below forgets that. On `[1, 1]`, the test `two-ones`, it gives 2 instead of 3.

<figure data-figure="one-late"></figure>

**Forgetting to stop at 0.** At position 1 of `[5, 2, 6, 1]`, the test `example-2`, `i - nums[i]` is -1. Python quietly reads the last stored sum there. Other languages read outside the list.

**Leaving out position `i`.** `prefix[i]` stops just before `i`. On `[1000]`, the test `one-big-value`, using it gives 0.

**Moving the start only forward.** A later window can start further back than an earlier one. On `[1, 1, 1, 5]`, the test `short-values-at-end`, the starts are 0, 0, 1, 0.

### Cost

One pass stores the sums and one pass uses them, so the time is O(n). For 100 positions that is about 100 additions to store the sums, then one subtraction per window. The stored sums take O(n) space, one entry more than the list.
