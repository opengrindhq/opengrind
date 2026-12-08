## Walk up one number at a time

Start at 1 and test each number. If a, b or c divides it, count it. Stop at the nth count. This is correct, and it's the first idea to try, but the walk is as long as the answer. The answer can be about two billion, so for the largest inputs this walk is too slow. O(answer) time, O(1) space.

## Count with inclusion-exclusion, then binary search

For any limit x, the ugly numbers up to x are counted by x // a + x // b + x // c. That counts a number divisible by two of the divisors twice, so take away the multiples of each pair's lcm. A multiple of all three was then counted three times and taken away three times, so add back the multiples of the lcm of all three, once.

The count never drops as x grows. So binary search for the smallest x whose count reaches n. Each count is a fixed handful of divisions, and the search takes about 31 steps for a limit of two billion. O(log M) time, where M is 2 * 10^9, and O(1) space.

## Walkthrough

Take n = 6 with a = 2, b = 3, c = 5. At x = 7 the singles give 3 + 2 + 1 = 6. The pair 2 and 3 shares multiples of 6, so take away 1: the count is 5, which is short of 6. At x = 8 the singles give 4 + 2 + 1 = 7, and again take away 1 for the multiples of 6. The count is 6, so the sixth ugly number is 8.
