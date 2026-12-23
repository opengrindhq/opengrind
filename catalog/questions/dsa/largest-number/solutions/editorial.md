## Pick the best next piece

We need an order for the pieces, but the obvious orders are wrong. Largest value first puts 34 before 9, and 349 is less than 934.

So the first digits matter. Text order, the order of words in a dictionary, looks at those. The picture below writes the pieces 121, 12, 34 and 9 in text order, largest first. Watch the last two.

<figure data-figure="text-order"></figure>

Text order puts 121 before 12, but 12 then 121 reads better. It never asked how the two look side by side.

So ask exactly that. For two pieces `a` and `b`, write `a` then `b`, and write `b` then `a`. The two joins have the same length, so the first digit that differs decides which is bigger. The piece that leads the bigger join should go first. If the joins are equal, either order gives the same digits.

Now build the answer one piece at a time. Scan the pieces left and keep the one that no other beats. Add it to the answer, and scan again. In the picture below, watch the row of tests: orange ones were already made.

<figure data-figure="pick-best"></figure>

Each of the `n` rounds scans up to `n` pieces, and each test joins and reads two pieces of up to `d` digits. That is O(n² · d) time, with `d` at most 10. The pieces and the answer take O(n · d) space. The waste is in the repeats: each round forgets what the last one learned.

## Sort by the pairwise join

The test tells us, for any two pieces, which goes first. That is all a sort needs. Hand it to the language's own sort as the comparison, often called a custom comparator.

The gain is the pairs we never test. If 34 goes before 12, and 12 goes before 121, then 34 goes before 121 too. In the picture below, orange cells are pairs settled that way.

<figure data-figure="sort-pairs"></figure>

These pieces arrive in a lucky order, so three tests are enough. In general a sort makes about `n log n`.

### Why it's correct

First, the test never contradicts itself. Comparing the two joins gives the same result as comparing each piece repeated forever: 12 as 121212…, and 121 as 121121…. Those are ordinary numbers after a decimal point, so they line up in one order.

Second, no other order does better. Suppose two neighbours stand the wrong way round. Swapping them makes their join bigger and moves no other digit, so the whole number grows. Keep swapping, and we end at the sorted order.

One trap is left. When every number is zero, the pieces join to `"00"` or longer, as in `nums = [0, 0]`. A zero goes behind every other piece. So if the first digit is zero, all of them are, and we return `"0"`.

### Cost

The sort makes about `n log n` tests, and each reads up to `2d` digits. That is O(n log n · d) time. The pieces and the joined answer take O(n · d) space.
