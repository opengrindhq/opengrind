## Multiply every pair

Any two elements can multiply to a value in the array, and nothing says which two. Big elements don't help much: their product is usually too big to be in the array at all.

The simplest way is to try them all. Multiply every two elements at different indices, and ask whether the product is in the array. Keep the greatest product that is. A hash set of the values answers "is it in the array?" in constant time.

The picture below walks the first example. Each cell of the grid is one pair. Green products are in the array, and crossed ones are not.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 10,000 elements make about 50 million pairs. That is O(n²) time and O(n) space for the set.

Look at the grid again. Nine of the ten products were never in the array. We spent most of the work making numbers we didn't need.

## Count values and try small factors

Turn the question round. The answer is always a value in the array, so start from a value and look for its two factors.

Factors come in pairs. If `a` divides `x`, its partner is `b = x ÷ a`. Once you pick `a`, there is nothing left to search for: just check that both are in the array.

The smaller factor can't be large. If both factors were above the square root of `x`, their product would be above `x`. So try `a = 1, 2, 3` and on, and stop once `a × a` passes `x`. The largest value, 100,000, needs only 316 tests.

Go through the values from largest to smallest. The first one that works is the answer, and the rest need no test.

In the picture below, each row is one value of the first example. Watch how much of the grid is shaded: those numbers are never tested.

<figure data-figure="factor-pairs"></figure>

### When the two factors are equal

9 is 3 × 3, and 3 is in the array. But the two elements must sit at different indices, and there is only one 3. So we count how many copies of each value there are, and equal factors need two.

Without the count, `[7, 49]` returns 49. The right answer is -1.

Different factors need one copy each. That holds when `a` is 1 and the partner is `x` itself: in `[1, 7]`, 7 is 1 × 7, and the two sit at different indices.

### Why nothing is missed

Take any two elements whose product is `x`. The smaller one is at most the square root of `x`, so the loop reaches it. Division then gives the other one. So a value is ruled out only when no pair makes it.

The square root itself must be tried too. On `[4, 2, 2]`, stopping one test early misses 2 × 2 and returns -1, not 4.

### Cost

Call the number of different values `d` and the largest value `M`. Counting takes one pass, and sorting the values takes O(d log d). Each value then needs at most √M tests, so the search is O(d√M). That is about 3 million tests at worst, against 50 million pairs.

The counts take O(n) space.
