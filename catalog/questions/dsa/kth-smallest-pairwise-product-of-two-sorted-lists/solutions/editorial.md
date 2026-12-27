## Make every product and sort

Both lists are sorted, but the products are not. A negative number turns the order of a whole row round, so we can't read place `k` off the lists.

The plain way is to make every product, sort them, and read place `k`. The picture below does this on the second example, one row at a time.

<figure data-figure="every-product"></figure>

It is correct. But two lists of 50,000 numbers make 2.5 billion products. That is O(n m log(n m)) time and O(n m) space, too much of both.

## Count the products for each value in turn

We don't need the products. We need to know how many are small. Guess a value, and count the products at most that value. If there are fewer than `k`, the answer is higher.

The count never makes a product. Take one number `x` of `nums1` and ask which `y` of `nums2` keep `x × y` at or under the guess:

- **`x` is positive.** `y` must be at most guess ÷ `x`, rounded down. These are at the left end of `nums2`.
- **`x` is negative.** Dividing by a negative turns the sign round, so `y` must be at least guess ÷ `x`, rounded up. These are at the right end.
- **`x` is 0.** Every product is 0. All of them count when the guess is 0 or more, and none otherwise.

`nums2` is sorted, so one binary search finds where the fitting numbers start or stop. The picture below counts for a guess of -6.

<figure data-figure="one-count"></figure>

Now try each value, starting at the smallest product. The first value whose count reaches `k` is the answer. Watch the counts: they stay level or rise, and never fall.

<figure data-figure="each-value"></figure>

One count takes O(n log m) time. But there may be 20 billion values to try, so this is still too slow.

## Binary search on the value

A higher guess keeps every product already counted, so the count never falls. That means one count settles many guesses at once.

Keep `lo` and `hi` with the answer always between them. No product is below -10^10 or above 10^10, so start there. Then count at the middle, `mid`.

- If the count reaches `k`, the answer is `mid` or less. Move `hi` onto `mid`, which may be the answer.
- If the count is too small, the answer is above `mid`. Move `lo` to `mid + 1`.

Stop when they meet. The picture below runs this on the same example. It counts 34 guesses, and 29 of them are so low that nothing counts.

<figure data-figure="halve-range"></figure>

### Why the answer is a real product

A guess need not be a product. But we return the first value whose count reaches `k`. The count only rises at a value some pair makes, so that value is a product.

### Where it goes wrong

**Rounding.** For a negative `x` the limit rounds up. Rounding it down returns -11 on `negative-divisor-trap`, but the answer is -9. Integer division in C++ and Java drops the fraction, which rounds a negative result up. Using that for a positive `x` returns -8 on `single-pair`, but the answer is -6.

**The middle.** `mid` must round down too. When `lo` is -5 and `hi` is -4, rounding toward zero gives -4 again, and the loop never ends.

### Cost

The range holds about 20 billion values, and each count halves it, so there are at most 35 counts. Each one does a binary search in `nums2` for every number of `nums1`. That is O(n log m log V) time, where V is the size of the range. Only a few numbers are kept, so space is O(1).
