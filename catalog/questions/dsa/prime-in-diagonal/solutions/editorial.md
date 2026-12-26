## Try every smaller divisor

Finding the cells is the easy part. The work is in proving that a large number is prime, because you must show that nothing divides it.

Start with the cells. In row `i`, the main diagonal is in column `i` and the other diagonal is in column `n - 1 - i`. So each row gives two cells, and the rest are never read.

Keep the best prime so far. A value that is not larger than the best can't change the answer, so skip it. Otherwise, check whether it is prime. The picture below walks the first example.

<figure data-figure="walk"></figure>

Row 1 reads the middle cell twice. That does no harm, because we want the largest value, not a sum.

How do we check a value? The direct way tries every number from 2 up to one less than it. If none divides it, it is prime. The picture below does this for 11, from the grid `[[2, 11], [4, 5]]`.

<figure data-figure="try-all"></figure>

This is correct, because no possible divisor is skipped. But a prime near 4 million needs almost 4 million tries. A grid of 300 rows has up to 600 values to check, so the worst case is over 2 billion tries. That is O(n · v) time, where `v` is the largest value, and O(1) space.

## Stop the search early

Divisors come in pairs. If 2 divides 10, so does its partner 5, because 2 × 5 = 10. If both numbers of a pair were above the square root, their product would be more than the value. So the smaller one is never above the root.

That means we can stop once `d × d` is more than the value. The picture below checks 11 again. Watch the orange numbers, which are never tried.

<figure data-figure="stop-early"></figure>

Two tries now do the work of nine. Trying small divisors in turn like this is called trial division.

The next picture runs it on the first example, one search at a step. Watch where 9 stops.

<figure data-figure="searches"></figure>

### Why nothing is missed

Both diagonal cells of every row are read, and a value is skipped only when it can't raise the best. Reading only the main diagonal fails on `[[2, 11], [4, 5]]`. It returns 5, but 11 is on the other diagonal.

If the search ends with no divisor, no number up to the root divides the value. A larger divisor would need a partner among those, so there is none.

The root itself must be tried. The only divisor of 9 between 1 and 9 is 3, and 3 × 3 = 9. A loop with `d * d < v` never tries 3, so it calls 9 prime.

### The trap: 1

The number 1 is not prime, but the search finds no divisor for it. The picture below shows code with no separate rule for 1.

<figure data-figure="one-called-prime"></figure>

So return false for any value below 2 before the search starts.

### Cost

There are at most `2n` values to check, and each takes at most about √v tries. Near 4 million, that is about 2,000 tries, so the whole grid takes about 1.2 million. That is O(n · √v) time. Only a few numbers are kept, so it is O(1) space.
