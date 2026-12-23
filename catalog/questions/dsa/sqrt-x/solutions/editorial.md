## Count up until it's too big

We can't call a square root function, but we can test any number. Square it, and see whether the square is more than `x`.

The simplest way is to try the numbers in order. Keep the last one whose square fits. Stop at the first square that is too big.

The picture below walks the fourth example, `x = 5`. Watch how many numbers each try crosses out.

<figure data-figure="one-by-one"></figure>

This is correct, because a larger number always has a larger square. Once one is too big, no later number can fit.

The cost is one try for each number up to the root, and one more. That is O(√x) time and O(1) space. For the largest `x`, the root is 46,340, so it takes 46,341 tries. Almost every try rules out only one number.

## Halve the range of possible roots

Ask one question of every number: does its square fit in `x`? Squares only grow, so the answers go from yes to no once, and never back. The picture below colours yes blue and no orange.

<figure data-figure="one-change"></figure>

So one try settles a whole side. That is why we try the middle number, not the next one.

Keep `low` and `high`, the first and last numbers still to try. Square the middle one, `mid`.

- If the square fits, save `mid` as the best answer so far. Then look for a larger one: move `low` to `mid + 1`.
- If the square is too big, so is every larger one. Move `high` to `mid - 1`.

Stop when `low` passes `high`. The picture below runs this on the same example. The colours of the picture above appear here one try at a time.

<figure data-figure="halve"></figure>

The number 5 is never tried: once 4 is too big, 5 must be too. A search over possible answers like this is called binary search on the answer.

### Why nothing is missed

A number is crossed out for one of two reasons. Its square is too big, or a larger number also fits. The root is neither, so it is never crossed out.

The loop always ends, because each try takes at least `mid` out of the range.

### Why we save the answer

The last number tried is not always the root. In the picture, the last try is 3, which is too big. The root is 2, saved two tries earlier. Returning the last `mid` would give 3.

### Two traps

**Rounding the wrong way.** The exact root of 7 is about 2.6. Rounded to the nearest whole number it is 3, but 3 × 3 = 9 is more than 7. The test `rounding-trap` catches this.

**Overflow.** For the largest `x`, the first `mid` is about a billion. Its square doesn't fit in a 32-bit integer, so the C++ and Java code use 64-bit integers.

### Cost

Each try removes about half of the numbers still to try. That is O(log x) time. On 5 both ways take 3 tries, but the gap grows fast. For the largest `x`, halving needs 31 tries where counting needs 46,341. Only a few numbers are stored, so space is O(1).
