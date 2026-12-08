## Count the ones, then check the count

For each number in the range, count its set bits, which are the ones in its binary form. Then check whether that count is a prime number. Add one to the total for each number that passes.

Every number up to a million has at most 19 set bits, so the only counts that matter are the primes up to 19: 2, 3, 5, 7, 11, 13, 17 and 19. Keep those in a small set, and the prime check is a single lookup. Remember that 1 is not prime, so a number with one set bit does not count.

The work is one count per number in the range. With at most 10,001 numbers and at most 20 bits each, that is a small, fixed amount of work per number. The total is O(k × b) time, where k is the number of values in the range and b is the number of bits, and O(1) extra space.

Walk through the second example, `left = 20` and `right = 23`. The four numbers have 2, 3, 3 and 4 set bits. Three of those counts are prime, so the answer is 3.
