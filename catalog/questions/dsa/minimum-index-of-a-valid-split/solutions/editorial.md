## Count both parts at every cut

A valid cut has to please both parts at once. Moving the cut to help one part can spoil the other.

The direct way tests each cut in turn. Count the values in the left part and find its dominant value, if it has one. Do the same for the right part. The first cut where both have one, and the two match, is the answer.

The picture below runs this on the first example, `nums = [4, 8, 8, 8, 3, 8]`. Watch the grid: each cut reads the whole list again.

<figure data-figure="both-parts"></figure>

It is correct, because it tests every cut in order. But for 100,000 places it can read the list almost 100,000 times. That is about 10 billion reads, so this is O(n²) time. The counts take O(n) space.

## Find the dominant value once, then move the cut

Which values are worth counting? Only one. **A value that dominates both parts also dominates the whole list.** The picture below shows why.

<figure data-figure="same-value"></figure>

The whole list has only one dominant value. Call it `x`. If a cut is valid, `x` must be the value that both parts share, so every other value can be ignored.

One pass over the list finds `x` and `count_x`, its number of copies. Then the cut moves from left to right:

- `left` is the number of copies of `x` in the left part. It goes up by one when the place that joins holds `x`.
- `right = count_x - left`, because every other copy is in the right part.

Compare each number with the size of its part. If `x` fills more than half of both, return `i`. This picture runs it on the same example. The grey cells are the reads we no longer make.

<figure data-figure="moving-cut"></figure>

### Why it never misses

At each cut, `left` and `right` are exact, so the test passes only when `x` really dominates both parts. No other value could make a cut valid. The cuts are tried from the smallest `i` up, so the first one that passes is the answer.

### Both parts must pass

On the second example, `[9, 2, 9, 9, 1]`, the left part passes at the very first cut. The right part doesn't.

<figure data-figure="no-valid-cut"></figure>

Code that tests only the left part returns 0 here. The test `left-side-only` catches it too.

### More than half, not half

Write the test as `2 * left > left_size`. It uses only integers, so nothing is rounded. With `>=`, a part that is exactly half `x` would pass. The test `exact-half-long`, `[1, 1, 2, 2, 2]`, shows that going wrong.

<figure data-figure="half-or-more"></figure>

A list of one place has no cut at all. The loop never runs, and the code returns -1.

### Cost

One pass counts the list and one pass moves the cut, with a few steps of work at each place. That is O(n) time. The counts can hold a different value for almost half the places, so the space is O(n).
