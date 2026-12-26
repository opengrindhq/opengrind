## Check every pair

One value can sit in many pairs, and `x` and `y` treat its two roles differently. The same number counts one way when it comes earlier, and another way when it comes later.

The simplest way is to try every earlier position `i` with every later position `j`. Work out `values[i] * x + values[j] * y`, and count the pair when that is `total`.

The picture below does this for the second example. The grid has one cell for every pair, and each step settles one.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 100,000 values make about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow.

## Count earlier products in one pass

Stop at one later position, `j`. Its own part of the sum, `values[j] * y`, is now fixed. So the earlier position must supply exactly the rest:

`values[i] * x = total - values[j] * y`

The left side is the earlier position's product. The right side is one number, the needed product. So we never have to try the earlier positions one by one. We only ask how many of them have that product.

Walk from left to right and keep a count of each product passed. A hash map does this: it finds a count by its key, here the product. At each position:

1. Work out the needed product, look up its count, and add it to the answer.
2. Record this position's own product, `values[j] * x`, for later positions to find.

Watch the grid below. One look now settles a whole column.

<figure data-figure="count-products"></figure>

When several earlier positions have the same product, one look counts them all. The next picture runs the third example, where every product is 0. Remembering only that a product was seen, without its count, would add 1 per look and return 2 instead of 3.

<figure data-figure="repeats"></figure>

### Why it is correct

Take any pair that gives the total. When the walk reaches its later position, the earlier product is already recorded, and it is the one being looked up. So the pair is counted then, and only then. A position with any other product would miss the total, so no wrong pair gets in.

### Three easy mistakes

**Recording the plain value.** The earlier value enters the sum multiplied by `x`, so its product must be the key. On `[1, 3]` with `x = 2`, `y = 1` and `total = 5`, the version below returns 0. The answer is 1.

<figure data-figure="raw-value"></figure>

**Recording before looking.** Then a position can pair with itself. On five 1s with `x = 1`, `y = 1` and `total = 2`, that returns 15 instead of 10.

**Swapping `x` and `y`.** On `[2, 1]` with `x = 1`, `y = 10` and `total = 21`, the swap returns 1. The real sum is 2 × 1 + 1 × 10 = 12, so the answer is 0.

### Cost

Each position costs one look and one record, and both take constant time on average. That is O(n) time. There can be n different products to record, so it is O(n) space: memory pays for the speed.

When all 100,000 values are equal, every pair can count. That is about 5 billion, so keep the answer in 64 bits.
