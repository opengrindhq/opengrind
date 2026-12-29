## Compare every pair

Rectangles with equal ratios can have very different sizes, so their numbers don't look alike. They can also sit anywhere in the list.

The simplest way is to check every pair. Dividing could round the ratios, and the question wants them exactly equal. So multiply instead. `w1 / h1` equals `w2 / h2` exactly when `w1 × h2` equals `w2 × h1`, because both sides are multiplied by the same `h1 × h2`.

The picture below runs this on `[[4, 6], [3, 2], [2, 3], [6, 9], [12, 8]]`. The grid has a cell for every pair: the row is the earlier rectangle, the column the later one. Equal products turn the cell green, and anything else crosses it out.

<figure data-figure="compare-all"></figure>

It is correct, because no pair is skipped. But one comparison settles only one cell. For 100,000 rectangles that is about 5 billion comparisons. This is O(n²) time and O(1) space, which is too slow.

## Reduce each ratio and count matches

Comparing is slow because equal ratios are written in different ways. If each ratio had one fixed form, we could count forms instead of comparing pairs.

Such a form exists. Cut a rectangle into equal squares, as large as possible, with nothing left over. Then write down how many squares it is across and down. The picture below does this to the same five rectangles.

<figure data-figure="same-cut"></figure>

The side of that square is the largest number that divides both the width and the height. It is called the greatest common divisor, or GCD. Euclid's algorithm finds it: replace `(a, b)` with `(b, a % b)` until `b` is 0, and `a` is the answer. For 4 and 6 that goes (4, 6), (6, 4), (4, 2), (2, 0), so the side is 2.

Now one pass is enough. Keep a count for each form in a hash map, a store that finds a value by its key. For each rectangle:

1. Divide its width and height by their GCD. The two results are the key.
2. Read how many earlier rectangles had that key, and add that to the total.
3. Raise that count by one.

The picture below runs this on the same list. Watch the grid: one look now settles a whole column.

<figure data-figure="count-shapes"></figure>

The "same before" line holds what each rectangle added: 0, 0, 1, 2 and 1. Together they make 4.

### Why it's correct

Dividing both numbers by the same amount keeps the ratio, so equal keys mean equal ratios. The other way holds too, because a ratio has only one form that can't be divided any further.

Each pair has an earlier rectangle and a later one. When the walk reaches the later one, the earlier one is already counted under the same key. So each pair is added exactly once.

Skipping step 1 breaks it. With the raw width and height as the key, `[[2, 4], [1, 2], [3, 6]]` gives 0, but the answer is 3. Swapping steps 2 and 3 breaks it too, because every rectangle then pairs with itself. On `[[7, 3]]` that gives 1 instead of 0.

The total needs a 64-bit integer. With 100,000 equal squares there are 4,999,950,000 pairs, more than 32 bits can hold.

### Cost

Euclid's algorithm takes O(log V) steps, where V is the largest side. For sides up to 100,000 that is about two dozen at most. Finding and changing a count takes constant time on average, so the whole pass is O(n log V) time. Every rectangle may have its own ratio, so the map takes O(n) space.
