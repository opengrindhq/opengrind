## Read both windows of every index

Each index asks two questions: do the `k` values before it never rise, and do the `k` values after it never fall? Call those two groups of values its windows. They slide along with the index, so there are a lot of values to read.

The simplest way is to read them. For every index with room on both sides, walk the window before it and look for a rise. Then walk the window after it and look for a fall. If neither turns up, the index is good.

The picture below does this on example 4, with `k = 3`. Each step tints one index's windows, and a pair that goes the wrong way turns red. Look down the columns: most values show up in the row above too.

<figure data-figure="every-window"></figure>

It is correct, because it checks the definition word for word. But one index can cost about `2k` comparisons. With 100,000 values and `k = 25,000`, that can pass a billion. This is O(n × k) time and O(1) space beyond the answer.

The waste is in the repeats. Moving the index by one adds one value to a window and drops one. Everything between was already compared.

## Measure the sorted runs on each side once

A window before index `i` passes when the values have not risen for at least `k` values in a row, ending at `i - 1`. So we don't need the window itself. We need one number per position: how long it has been since the last rise.

That number is cheap, because each one comes from its neighbor. Call it `dec[end]`, the length of the run ending at position `end` that never rises. If `nums[end]` is no higher than the value before it, the run goes on and `dec[end] = dec[end - 1] + 1`. If it is higher, a new run starts at 1.

The picture below walks the list once. Watch the blue run grow by one value a step, and start over at each rise.

<figure data-figure="falling-runs"></figure>

The other side is the mirror image. `inc[start]` is the length of the run that starts at position `start` and never falls. It depends on the position after `start`, so this walk goes from right to left.

<figure data-figure="rising-runs"></figure>

Now an index takes two looks: `dec[i - 1]` and `inc[i + 1]`. It is good when both are at least `k`. In the picture below, the brackets mark the windows. The index passes when the tint fills both.

<figure data-figure="two-looks"></figure>

Saving an answer for every position so later steps can reuse it is called precomputing. Carrying each answer from its neighbor is a small case of dynamic programming.

### Why it's correct

A run ending at `i - 1` with at least `k` values covers the whole window, so no rise is inside it. A shorter run was stopped by a rise, and that rise is inside the window. So `dec[i - 1] >= k` says exactly what reading the window would say. The same holds for `inc[i + 1]` on the other side.

Two details break near misses:

- **Equal values keep a run going.** Comparing with `>` instead of `>=` returns nothing on `all-equal-run`, where the answer is `[3]`.
- **The value at `i` belongs to neither window.** Reading `dec[i]` and `inc[i]` counts it in both. On `high-values` that returns `[2, 4]` instead of `[3]`.

### Cost

There are two walks to fill `dec` and `inc`, and one more to test each index. Each step does constant work, so this is O(n) time, whatever `k` is. The two extra lists hold `n` numbers each, so it is O(n) space.
