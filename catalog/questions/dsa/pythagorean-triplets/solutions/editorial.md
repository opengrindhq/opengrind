## Check every triple

Testing one triple is easy. The hard part is how many triples there are, and that the list order doesn't say which value is the longest side.

The simplest way is to try them all. Put the three values in order. Only the largest can be the longest side, because its square must equal the other two squares added together. So one test settles the triple.

The picture below walks `nums = [10, 2, 6, 8, 1]`. The grid has one cell for every triple. Watch how little each test rules out.

<figure data-figure="every-triple"></figure>

It is correct, because no triple is skipped. But a list of 1,000 values has about 166 million triples. That is O(n³) time and O(1) space, which is too slow.

## One largest square at a time

Square every value first, and sort the squares. Now fix one square as the largest of the triple. Call it the **target**. We need two squares before it that add up to it.

Put `i` on the smallest square and `j` just before the target. Add the two, and call the sum the total:

- **It equals the target.** Return true.
- **It is too small.** `j` is on the biggest partner left. So the square at `i` is too small with every other partner too. Move `i` right.
- **It is too big.** `i` is on the smallest partner left. So the square at `j` is too big with every other partner too. Move `j` left.

The picture below runs this on the same list, where the target is 100. Watch the grid: one total crosses out the rest of a row.

<figure data-figure="one-target"></figure>

Every miss there was too small. The next picture uses another list, `[6, 7, 8, 9, 10]`, where the first total is too big. This time a column goes.

<figure data-figure="too-big"></figure>

Moving two positions toward each other like this is called two pointers.

### When the answer is false

If `i` and `j` meet, the target has no pair. Take the next smaller square as the target and start again. The larger squares are no longer needed, because two squares that add up to the target are both smaller than it.

The picture below shows this for `[2, 3, 5, 7, 11]`. Six totals rule out all ten triples.

<figure data-figure="next-target"></figure>

### Why nothing is missed

Every triple has a largest square, and each square that could be the largest gets its turn as the target. For one target, a square is dropped only when no partner left can work with it. So a pair that works is never crossed out.

Repeated values need no special care. `i` and `j` are always at different positions. In `[3, 3, 3]`, the only total is 9 + 9 = 18, too big for 9, so the answer is false.

### Easy mistakes

- **Adding the values, not their squares.** The picture after this list shows why that fails.
- **Trusting the list order.** In `[13, 5, 12]` the longest side comes first. A check that expects it last returns false.
- **Trying only the largest square as the target.** A bigger value that is in no triple can hide a smaller triple that works.

<figure data-figure="values-not-squares"></figure>

### Cost

Sorting takes O(n log n). For one target, each step moves `i` or `j` one place closer, so it takes fewer than `n` steps. With up to `n` targets, that is O(n²) time: at most about 500,000 totals for 1,000 values. The squares take O(n) space.
