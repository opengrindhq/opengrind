## Keep a product and a sum in one loop

Multiplying and adding digits is easy. The hard part is getting them: `n` is one number, and the code can't see its digits yet.

The simplest way turns `n` into text and reads one character at a time. One loop multiplies the digits, and a second loop adds them. For a number of six digits, that is twelve small steps. It is correct and fast enough, but it reads every digit twice and stores the digits again as text.

Arithmetic can get the digits without the text. **The remainder of `n` divided by 10 is always the last digit.** Dividing by 10 without the remainder drops that digit and leaves the others. So `n % 10` takes a digit, and `n // 10` gets the next one ready.

One loop is enough for both results. Each pass takes a digit, multiplies it into the product, adds it to the sum, and drops it. This saves the text and the second loop. For numbers this small you won't notice the gain.

The picture below shows two passes on `82`, one write at a time. Watch the last column: it shrinks until no digit is left. The code calls the sum `total`.

<figure data-figure="one-pass-slowly"></figure>

### Why it's correct

Each pass drops exactly one digit, and only after using it in both results. The loop stops when `n` is 0, which means no digit is left. So every digit is used once in the product and once in the sum. The digits come out from last to first, but the order doesn't change a product or a sum.

The starting values matter. The product starts at 1, because 1 times the first digit taken is that digit. If it started at 0, it would stay 0, and `82` would give -10. The sum starts at 0.

A number with one digit needs no special case. Its product and its sum are both that digit, so the answer is 0.

### What a 0 does

A 0 needs no special case either. It makes the product 0, and no later digit can change that. The sum still needs every digit. The picture below shows this on `705`.

<figure data-figure="keep-the-zero"></figure>

Two shortcuts look tempting here, and both are wrong.

**Skipping the 0.** A 0 adds nothing to the sum, so it seems safe to ignore. But the product must become 0.

<figure data-figure="skipped-zero"></figure>

**Stopping at the 0.** The product is settled, so the loop seems finished. But the digits before the 0 are not in the sum yet.

<figure data-figure="stopped-early"></figure>

The test `2050` catches both. The answer is -7, but skipping gives 3 and stopping gives 0.

### Cost

There is one pass for each digit. The largest input, 100,000, has six digits, so there are at most six passes. The number of digits grows with the logarithm of `n`, so this is O(log n) time. We keep only a few numbers, so it is O(1) space.
