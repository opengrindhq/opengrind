## Build every painting

The color of one cell limits the cells beside it and below it, so we can't just multiply the choices. It is easier to think in whole rows. Only 12 rows are allowed on their own. Six use two colors, like R Y R, and six use all three, like R Y G.

The simplest way is to build every painting from the top down. Start with those 12 rows. Under each painting, add every row that differs from the one above it in all three columns.

The picture below does this for `n = 2`. Watch how many cells turn green for each top row.

<figure data-figure="every-pair"></figure>

It is correct, because every allowed painting is built once. But each extra row makes the list about 4.6 times as long. Two rows have 54 paintings, and ten rows have 10,107,954.

A painting has at most 5 rows that fit under it, and copying one takes up to `n` steps. So the time and the space are both O(5ⁿ · n).

## Count rows of two kinds

We only want the number of paintings, not the paintings. To add a row, only the last row matters, because the new row touches no other.

The green cells show something better. All six two-colored rows have five rows that fit under them. All six three-colored rows have four. The picture below shows which ones.

<figure data-figure="rows-below"></figure>

This holds for every row of a kind. Any two-colored row is R Y R with the colors renamed, and renaming colors doesn't change what fits. The same goes for R Y G and the three-colored rows.

So put the paintings in two groups, by the kind of their last row, and keep only the size of each group. Both start at 6. For each new row:

- **New two-colored count:** 3 × the old two-colored count + 2 × the old three-colored count.
- **New three-colored count:** 2 × the old two-colored count + 2 × the old three-colored count.

The picture below runs this for `n = 5`. Watch the bottom line move up to become the old counts.

<figure data-figure="two-counts"></figure>

This is dynamic programming: the counts for each height come from the counts for the height before.

### Why it is correct

Take any allowed painting and remove its last row. What is left is an allowed painting one row shorter, and it sits in exactly one of the two groups. So each painting is counted once, and none is missed.

The counts grow fast, so take each sum modulo 10^9 + 7. The remainder of a sum or a product depends only on the remainders of its parts, so the final remainder is right.

Three slips break it:

- **Replacing a count too early.** If the two-colored count changes first, the three-colored sum reads the new value. For `n = 2` that gives 102, not 54. Work out both sums, then replace both.
- **Forgetting the last remainder.** Both counts are below the modulus, but their sum may not be. For `n = 14` the sum is 1,376,370,525, and the answer is 376,370,518.
- **Multiplying in 32 bits.** Three times a count near a billion is too big for a 32-bit integer. Use a 64-bit type in C++ and Java.

### Cost

Each extra row costs two short sums, so the time is O(n). Only two counts are kept, so the space is O(1).
