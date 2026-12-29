## Recompute both sides at every split

One cut goes through both lists, and it makes four parts. A split is fair only when all four sums agree, so no single number can settle it.

The direct way tests every cut. Add up the left part and the right part of `a`, do the same for `b`, and compare the four sums.

The picture below runs this on the first example. Its grid has one row for each split. Blue numbers go into the left sums and orange numbers into the right sums.

<figure data-figure="every-split"></figure>

It is correct, because it checks exactly what the question asks, at every cut. But each row adds up both whole lists again. With 100,000 numbers in each list, that is about 20 billion additions. The time is O(n²), and the space is O(1).

Compare one row with the next. Only one number of each list changed colour. Everything else was added up a second time for nothing.

## Running left sums

Look at `a` alone. Its two parts always add up to its total. If the parts are equal, each one is half the total. The same holds for `b`.

All four parts must match, so both lists need the same half. That gives us two checks before we test any cut:

- The two totals must be equal. If they differ, the halves differ, and the answer is 0.
- The total must be even. Two equal integers can't add up to an odd number, so the answer is 0 again.

Now we know the target, `half`. A split is fair exactly when the left sum of `a` and the left sum of `b` both equal `half`. The right parts need no adding up: each is `total - half`, which is `half` too.

The left sums are cheap to keep. When the cut moves one place right, each left part gains one number. So we carry two sums along and add one number to each.

The picture below runs this on the same example. Watch the grid: each split now reads two numbers, and the grey ones are skipped.

<figure data-figure="carry-sums"></figure>

A sum of everything up to a position is called a prefix sum. Here two variables hold it, one for each list, because each split needs only its own.

### Don't stop early

Numbers can be negative, so a left sum can go past the half and come back. It can also reach the half more than once. The picture below runs the last example, where two splits are fair. A walk that stops as soon as `a` passes the half would return 0.

<figure data-figure="both-at-half"></figure>

### Compare the totals

It is easy to give each list its own half and forget to compare them. The picture below makes that slip on `a = [1, 2, 3, 0]` and `b = [2, 3, 1, 4]`.

<figure data-figure="never-compared"></figure>

The opposite slip is to compare the two left sums only with each other. On `[7, 7, 7, 7]` twice, the left sums agree at all three cuts. Only the middle cut has 14 on every side.

The last trap is the end of the list. The cut can't come after the last number, since the right parts would be empty. On all zeros, a loop that goes one step too far counts a split that isn't there.

### Cost

One pass finds the totals and one walks the splits, so this is O(n) time. It keeps a few numbers, whatever the length, which is O(1) space.
