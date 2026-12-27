## Swap with the front, then slide

With a spare array this would be an ordinary merge. Without one, every place we want to write already holds a value we still need.

A swap loses nothing, so let's use swaps. Fill `first` from the left. Both arrays are sorted, so the smallest value left is either `first[i]` or the front of `second`. If the front of `second` is smaller, swap the two.

Now `second` may be out of order, because a big value came in at its front. Slide that value right, one place at a time, until `second` is sorted again.

The picture below runs this on the second example. Watch the purple value: it moves only one place per step.

<figure data-figure="slide"></figure>

It is correct, because each place in `first` gets the smallest value left. Skip the slide and it breaks: the front of `second` is no longer its smallest value. On the second example, `first` would end as `[1, 10]`.

Each of the `n` places in `first` can cost up to `m - 1` slides. With 20,000 values in each array, that is close to 400 million slides. This is O(n · m) time and O(1) space, which is too slow.

### Why matching positions aren't enough

It is tempting to compare `first[i]` with `second[i]` only, and never slide. The picture below runs that on `first = [1, 5]` and `second = [2, 3]`. Watch the 2.

<figure data-figure="same-index"></figure>

`first` ends as `[1, 3]`, but it should be `[1, 2]`. A value can belong many places away, so we must compare values at different positions too.

## Gap method

Sliding is slow because each move covers one place. So move values far first, and fix the small mistakes later.

Read the two arrays as one row of `n + m` positions. Position `k` is `first[k]` while `k` is less than `n`. After that it is `second[k - n]`.

Pick a gap of half the row, rounded up. Compare every two values that far apart, from left to right, and swap them when the left one is bigger. Then halve the gap, rounding up, and pass over the row again. Stop after the pass with a gap of 1.

The picture below shows every comparison on the second example. Watch the marked pairs move closer together: 3 apart, then 2, then 1.

<figure data-figure="gap-walk"></figure>

This is the gap method, the same idea as Shell sort: compare far apart first, then closer.

### Why one pass per gap is enough

The last pass only compares neighbours, once. That can't sort just any row. It works here because every earlier pass leaves little to fix.

Color the values that belong in `first` blue and the rest orange. Each array is sorted, so only one stretch of the row is mixed: some orange values, then some blue ones. The picture below shows the row after each pass. Watch that stretch get shorter.

<figure data-figure="passes"></figure>

A pass with gap `g` swaps an orange value with a blue one `g` places to its right. The mixed stretch keeps its shape, orange then blue. If it was at most `2g` long, it is at most `g` long afterwards.

The first gap is at least half the row, and each later gap is at least half the one before. So the rule holds in every pass. After gap 1 the stretch is at most one place long, and one place can't be mixed.

Nothing here depends on where we split blue from orange. Every split ends up unmixed, so the whole row is sorted.

### Where it breaks

- **Rounding down.** A gap of 3 would be followed by 1, which is less than half of 3. On `first = [-5, -1, 3]` and `second = [-4, 0, 2, 8]`, `first` ends as `[-5, -1, -4]`.
- **Stopping at 2.** Neighbours are never compared. The second example ends with `first = [1, 3]`.
- **Never stopping.** Half of 1, rounded up, is 1 again. The code must end the loop itself after gap 1.

### Cost

Each pass makes fewer than `n + m` comparisons. The gap halves each time, so there are about log₂(n + m) passes. For 40,000 values that is 16 passes and about 600,000 comparisons.

That is O((n + m) log(n + m)) time. We store only a few positions and values, so it is O(1) space.
