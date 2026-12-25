## Walk up one number at a time

The multiples of one number are easy: the nth multiple of 3 is `3 × n`. With two numbers their multiples mix, and some are shared. So the nth one isn't a single multiplication away.

The simplest way is to test 1, 2, 3 and so on. Count each number that `a` or `b` divides, and stop at the nth. The picture below walks the fourth example, with 2 and 3.

<figure data-figure="test-each"></figure>

It is correct, because every smaller number was tested first. But it takes as many tests as the answer, which can be 40 trillion. That is O(answer) time and O(1) space.

## Merge the multiples of a and b in order

Most of those tests can be wasted. When `a` and `b` are large, nearly every number is crossed out.

So skip straight to the multiples. Keep the next multiple of `a` and the next multiple of `b`. The smaller one is the next magical number. Take it, and move that row on.

In the picture below, watch 6. It is next in both rows, so it is taken once and both rows move on.

<figure data-figure="merge"></figure>

Each step finds one magical number, so this is O(n) time and O(1) space. With `n` at a billion, that is still too slow. We need to reach the nth number without visiting the ones before it.

## Count up to a limit, then binary search

Turn the question round. Finding the nth magical number is hard, but counting them up to a limit takes a few divisions.

Up to 12 there are `12 / 2 = 6` multiples of 2 and `12 / 3 = 4` multiples of 3. The picture below shows what that sum gets wrong, and how to repair it.

<figure data-figure="one-count"></figure>

The numbers both `a` and `b` divide are the multiples of their least common multiple (LCM), the smallest number both divide. So the count up to `x` is `x / a + x / b - x / LCM`, each rounded down. This is called inclusion-exclusion.

A larger limit never has a smaller count. The picture below shows the count at each limit. Watch where the columns first reach the top of the orange band.

<figure data-figure="count-grows"></figure>

We want the first limit whose count reaches `n`. Keep two limits, `lo` and `hi`, with the answer always between them. The first `n` multiples of the smaller number are all magical, so `hi` can start at `n × min(a, b)`. Then count at the middle limit, `mid`.

- If the count reaches `n`, the answer is `mid` or less. Move `hi` onto `mid`.
- If it doesn't, the answer is above `mid`. Move `lo` to `mid + 1`.

Stop when `lo` and `hi` meet. Halving a range of possible answers like this is called binary search on the answer.

<figure data-figure="halve-limits"></figure>

### Why the answer is magical

The count goes up only at a magical number. The answer is the first limit where the count reaches `n`, so the count went up there.

That is why we can't stop as soon as a count equals `n`. In the picture, 11 already has 7, but 11 isn't magical. The answer is 10.

### Where it goes wrong

- **No correction.** In `overlap-counts`, 6 counts twice, and the search returns 6 instead of 8.
- **The product instead of the LCM.** 12 and 18 share 36, not only 216. In `common-factor` the product gives 7452 instead of 9000.
- **The remainder too early.** The search compares sizes, and a remainder loses the size. Search the true values, and take the remainder once at the end.

### Cost

Each count is three divisions. The range starts at no more than 40 trillion limits, so at most 46 counts are needed. Finding the LCM takes one short loop. That is O(log(n × min(a, b))) time and O(1) space. The limits pass 32 bits, so keep them in 64-bit integers.
