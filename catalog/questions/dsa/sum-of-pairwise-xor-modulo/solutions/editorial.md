## Try every pair

One XOR is easy to work out. The trouble is how many there are.

XOR, written `^` in code, compares two numbers in binary, digit by digit. It gives a 1 in each place where they differ. So work out `x ^ y` for every pair and add the results.

The picture below runs this on the fourth example, `arr1 = [1, 7, 0]` and `arr2 = [4, 6, 5]`. The first grid holds the XOR of each pair. The other three grids hold the same nine pairs, one grid for each binary place. A pair is tinted in a grid when its two numbers differ in that place: blue at its own step, orange after that.

<figure data-figure="every-pair"></figure>

This is correct, because no pair is skipped. But 100,000 numbers in each array make 10 billion pairs. That is O(n²) time and O(1) space, which is far too slow. We need the total without visiting the pairs.

## Count differing pairs per bit

A binary digit is also called a bit. Each tinted cell adds the value of its place: 1, 2, 4 and so on. So the answer needs only one thing from each grid, the number of tinted cells.

That number is easy to find, because a grid depends on just one digit of each number. The picture below looks at the 1s place alone. It splits each array into numbers with a 1 there and numbers with a 0.

<figure data-figure="one-place"></figure>

A pair differs when one number has a 1 and the other has a 0. That can happen two ways round. So with `n` numbers in each array, the count is:

`ones1 * (n - ones2) + (n - ones1) * ones2`

Here `ones1` and `ones2` are how many numbers in each array have a 1 in this place. Multiply the count by the place value, and add it to the total. Then do the next place.

The picture below fills all three grids this way. Check them against the first picture: the same cells are tinted.

<figure data-figure="place-by-place"></figure>

In code, `(x >> b) & 1` moves the digit at place `b` to the end of `x` and reads it. The place is worth `1 << b`, which is 2 to the power `b`.

### Why it is correct

An XOR is the sum of the place values where its two numbers differ. Each of those is one tinted cell, in one grid. Trying every pair adds the tinted cells pair by pair. This approach adds the same cells grid by grid, so the totals match.

### Mistakes that fail

**Counting pairs where both digits are 1.** That is AND, not XOR. On `arr1 = [1]` and `arr2 = [2]` it returns 0, but the answer is 3. The test `and-trap` catches it.

**Stopping too early.** The largest value, 10^9, has a 1 in the place worth 2^29. So the loop must reach `b = 29`. The code goes to 30, which is harmless. A loop that ends at 28 returns 463129088 on the test `single-large`, not 1000000000.

**Leaving the modulo to the end.** The full sum can reach about 10^19, which is too big for a signed 64-bit integer. Take the remainder after each place instead. That is safe, because taking remainders along the way doesn't change the final remainder. In C++ and Java, the test `full-row` catches this.

JavaScript has a tighter limit: its plain numbers are exact only up to 2^53. One place can add more than that, so the code uses `BigInt`.

### Cost

There are 31 places, and each takes one pass over both arrays. The 31 doesn't grow with the arrays, so this is O(n) time. Only a few counters are kept, so it is O(1) space.
