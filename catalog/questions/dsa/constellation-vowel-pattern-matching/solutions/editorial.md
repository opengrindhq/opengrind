## Cut each piece off the front

Recognising one vowel is easy. The hard part is knowing where each vowel starts, and when to write a `#`.

The left end of the grid answers the first question. If the top left cell is `#`, the whole column is a divider. Otherwise a vowel starts there, and it is always three columns wide. So cut that piece off, look up its shape, and repeat on the grid that is left.

When the piece is a divider, don't write a `#` yet. We can't tell whether another vowel follows. Just remember that there was a gap. Write one `#` when the next vowel arrives, and only if the answer already has a letter.

The picture below runs this on the fourth example. Watch the grid at the bottom. Everything still in it is copied again at every step.

<figure data-figure="cut-front"></figure>

The answer is right, but the copying adds up. This grid has 13 columns, and the steps copy 12, 9, 6, 5, 4, 1 and 0 of them, which is 37. A grid of 100,000 columns filled with vowels needs more than a billion column copies. That is O(N²) time, and O(N) space for the copy.

## Scan the columns in blocks

Nothing in the grid changes, so there is no need to cut it. Keep the number of the column where the next piece starts, and move that number instead.

One question decides each step: is the top cell of this column a `#`?

- **Yes:** it is a divider. If a galaxy is being read, it is finished, so move it to the list of finished galaxies. Then step over this one column.
- **No:** a vowel starts here. Read its nine cells, look up the letter, and jump past all three columns.

At the end, join the finished galaxies with one `#` between each two. If the grid doesn't end in a divider, the last galaxy is still open, so finish it first.

In the picture below, watch the second divider of the gap. No galaxy is open by then, so it changes nothing.

<figure data-figure="walk"></figure>

### Why it never misreads a vowel

A step always starts at a divider or at the first column of a vowel. That is true at column 0. A divider step moves one column, and a vowel step moves three. Both land exactly where the next piece begins, so it stays true.

The jump matters. Suppose we move on by one column after a vowel and look again. The picture below tries that on the second example.

<figure data-figure="false-vowel"></figure>

The end of the I and the start of the U look like an O. The result is `IOU`, but the answer is `IU`.

The `#` has its own trap. Writing one for every divider column turns a gap of five into `U#####U` in the test `wide-gap-trap`. Writing one for every gap still fails on `edge-dividers`, where the gaps are at the two ends. Joining finished galaxies avoids both, because a `#` only ever goes between two of them.

### Cost

Each column is read once, as a divider or as part of one vowel. A vowel is always nine cells, so looking it up takes constant work. That is O(N) time. The letters take O(N) space.
