## Extend one element at a time

With `m = 30` there are over a billion values, and even an array of two has far too many pairs to try. We need to count arrays without listing them.

Start with one value and ask who can sit next to it. Call those values its partners. The picture below finds the partners of every 3-bit value when `k = 1`. Watch the lines of values that have the same number of set bits (bits equal to 1).

<figure data-figure="partners"></figure>

Values with the same number of set bits have the same number of partners of each kind. So a value is described by one number, from 0 to `m`.

The counts follow a rule. Take a value with `r` set bits, and a partner with `q`:

- **The shared bits.** Pick `k` of the value's `r` set bits. That is C(r, k), the number of ways to choose `k` things from `r`.
- **The partner's other bits.** It has `q - k` more, and they must go where the value has a zero. That is C(m - r, q - k).

Multiply the two. Choosing from all `m` places instead would count partners that share too much. On the first example that mistake gives 60, not 12.

Now grow the arrays. For each number of set bits, keep how many good arrays end at **one** given value of that kind. To add an element, go through its partners and add up their counts.

<figure data-figure="one-more-element"></figure>

**Why it's correct.** Take the last value off a good array, and what is left is a good array that ends at a partner. So each array is counted once, under the value before its last.

**The last step.** Each count stands for one value, and C(m, r) values have `r` set bits. Multiply before adding. Without that, the second example gives 5, one for each kind, and not 16.

**Cost.** Each new element takes `(m + 1)²` products, so the time is O(n · m²). The partner counts take O(m²) space. For the largest input that is about 96 million products, too slow in Python.

## Double the jump

Every step above uses the same partner counts. Only the blue column changes. So we can work on the step itself, and make it longer.

Take two steps in one go. Between the two ends is a middle value, and only its number of set bits matters.

<figure data-figure="two-jumps"></figure>

Do that sum for every pair of ends, and we get a new grid: the ways to go two places. Do the same to the new grid, and it covers four places. Each time, the jump doubles.

An array of `n` values has `n - 1` places to cross. Any number is a sum of different powers of two, so a few of these jumps cross it exactly. In the picture below, `n = 6` needs five places, and 5 = 1 + 4.

<figure data-figure="doubling"></figure>

The last column is the same as before, and the answer is again 6171. Three lengths were never worked out.

**Why it's correct.** Every way across two places passes through exactly one middle value. So multiplying and adding over the middles counts each way once. The same holds when each half is itself a longer jump.

**The standard name.** The grid is a matrix, and this sum is how two matrices are multiplied. Raising a matrix to a power by squaring it again and again is called matrix exponentiation.

**The traps.** Cross `n - 1` places, not `n`. One step too many gives 24 on the first example. Take the remainder after each sum, and use 64-bit products, or `BigInt` in JavaScript.

**Cost.** One squaring takes about `m³` products. For `n = 100000`, 17 squarings reach past every place, about half a million products in all. So the time is O(m³ · log n). The grids take O(m²) space.
