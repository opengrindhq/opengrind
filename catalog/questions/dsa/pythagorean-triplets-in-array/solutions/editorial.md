## Try every triple

Testing one triplet takes a single line. The hard part is how many sets of three an array holds.

Two things can be settled first. A triplet of values is listed once, so we drop the repeated values. We also put the rest in order, so the answer comes out in the order asked for.

Then try everything. Take each value as the largest one, `c`. For each `c`, try every pair of smaller values, `a` and `b`, and keep the pairs with `a² + b² = c²`.

The picture below walks `nums = [12, 5, 15, 9, 13, 5, 11]`. The grid has a cell for every pair of smaller values: the row is `a`, the column is `b`. Each step takes one `c` and tries every pair below it.

<figure data-figure="every-pair"></figure>

It is correct, because no triple is skipped. Over all the steps it adds up 20 pairs for only six values.

With `n` values there are about n³/6 triples. For 2,000 values that is about 1.3 billion, so O(n³) time is too slow. The sorted values and their squares take O(n) space.

## Fix the largest value and scan the rest

Look at one `c`. We need two smaller squares that add up to `c²`. The squares are in order too, and that lets one sum rule out many pairs.

Put `i` on the smallest value and `j` on the one just below `c`. Add their two squares:

- **The sum is too small.** The value at `j` is the biggest partner left. So the value at `i` falls short with every other partner too. Move `i` right.
- **The sum is too big.** The value at `i` is the smallest partner left. So the value at `j` goes over with every other partner too. Move `j` left.
- **The sum matches.** Write the triplet down. Any other partner would change the sum, so both values are done. Move `i` right and `j` left.

When `i` and `j` meet, take the next `c`. Moving two ends toward each other like this is called two pointers.

The picture below runs this on the same array. Red cells are the pairs ruled out for the current `c`. They clear when `c` changes, because a pair that missed one square may match the next. Watch `c` = 15: three sums settle all ten pairs.

<figure data-figure="close-in"></figure>

The whole run takes 8 sums, where trying every pair took 20.

### Why nothing is missed

A pair leaves the search in only three ways. Its sum was worked out, one of its values had already failed with its best partner, or one of them had already found its match. So a pair that matches is always reached.

A match doesn't end the search for that `c`. With 7, 15, 20, 24 and 25, the value 25 is the largest in two triplets: 7, 24, 25 and 15, 20, 25. That is why `i` and `j` keep moving after a match.

The order takes care of itself. `c` only grows from one search to the next, and `i` only grows within one. So the triplets come out sorted by `c`, then by `a`.

### Why repeats must go first

Suppose we sort the array but keep the repeated values. The picture below shows this on `nums = [4, 3, 5, 4, 3]`. Watch the last two steps.

<figure data-figure="found-twice"></figure>

After the match, `i` and `j` move onto copies of the same two values. The triplet 3, 4, 5 is listed twice. Keeping each value once prevents this.

### Cost

Sorting takes O(n log n) time. For each `c`, every sum moves `i` or `j` inward, so there are fewer than `n` sums. That makes O(n²) time, at most about 2 million sums for 2,000 values. The sorted values and their squares take O(n) space, besides the answer itself.
