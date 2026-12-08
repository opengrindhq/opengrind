## Test every number in the range

For one query, walk from `left` to `right`. For each number, check that it is prime by trying every divisor from 2 up to one less than the number, and check that every digit is 2, 3, 5 or 7. Count the numbers that pass both checks. This is correct, and one query over a short range is quick. But the prime test is slow for big numbers: a prime near 8000 takes about 8000 divisions to confirm, and one query covering the whole table needs millions of divisions. With 100 such queries the same numbers are tested again and again, which is far too slow. The cost is about O(T * N^2) time in the worst case, with N the largest right end, and O(1) extra space.

## Decide once, then count ranges

Whether a number qualifies does not depend on the query. Mark the primes up to 8000 with a sieve. For each prime, check its digits. Then walk from 1 to 8000 and keep a running total of qualifying numbers, so `prefix[n]` is how many qualify up to `n`.

A query from `left` to `right` has `prefix[right] - prefix[left - 1]` qualifying numbers: the total at its right end, minus the total just before its left end. That subtraction keeps both ends.

Walk through the example query from 50 to 80. Up to 49 the qualifying numbers are 2, 3, 5, 7, 23 and 37, so `prefix[49]` is 6. Up to 80 they add 53 and 73, so `prefix[80]` is 8. The answer is 8 - 6 = 2.

The sieve and digit checks cost a fixed amount of work, since 8000 is the limit. After that each query is O(1) time and each table is O(N) space. Compared with testing every number, the work per query no longer depends on the range length.
