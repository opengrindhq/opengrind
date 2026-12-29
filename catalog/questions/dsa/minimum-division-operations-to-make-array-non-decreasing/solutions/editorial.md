## Trial division for each element

Changing one number changes what the number before it is allowed to be. And it isn't clear how far a number can fall. So start with a single number.

The picture below takes the 30 from the second example. Watch which divisor is left after one operation, and then after another.

<figure data-figure="two-values"></figure>

One operation always leaves the smallest prime factor, the smallest prime that divides the number. A prime divides by 1 and stays the same. So each number has only two possible values: itself, or its smallest prime factor.

Which one should each number take? The first number can't tell, because its choice matters to everything after it. The last number can. Nothing comes after it, so it stays as it is.

That sets a limit for the number before it. Now walk from right to left:

- A number at or under the limit stays, and becomes the new limit.
- A number over the limit must drop to its smallest prime factor, for one operation. That becomes the new limit.
- If the smaller value is over the limit too, the answer is -1.

The picture below runs this on the fourth example. Follow the limit in orange.

<figure data-figure="walk"></figure>

### Why it never pays to divide early

Keeping a number that fits is free. It also leaves the highest limit that number can give, and a higher limit never makes the left side harder. When a number doesn't fit, there is no choice. Taking the best local choice each time like this is called a greedy algorithm.

### Finding the smallest prime factor

Try 2, then 3, and so on, and stop at the first divisor that works. If none works up to the square root, the number is prime. This is called trial division.

<figure data-figure="try-divisors"></figure>

The 9 and the 11 both try 2, and so does the 35. Every number repeats the same small divisors. In `same-prime-row`, the prime 999,983 appears 100,000 times. Each copy tries almost 1,000 divisors, about 100 million in all.

With `M` the largest number, that is O(n × √M) time. The list of factors takes O(n) space.

## Sieve the smallest prime factors, then scan from the right

The walk is already fast. Only the search for factors is slow, so do it once for every value up to the largest number.

Turn the search around. Don't ask each number for its divisors. Let each divisor write itself on its multiples, in one table. This is a sieve, the method often used to list primes.

The order matters: go from the largest divisor down to 2. A smaller divisor then writes over a larger one, so the smallest is what remains. The picture below builds the table for the fourth example.

<figure data-figure="sieve-table"></figure>

The walk stays the same, but each second value is now one lookup. The picture below runs it on the third example, which has no answer.

<figure data-figure="dead-end"></figure>

### Traps

Dividing a number that already fits wastes an operation. On `needless-drop-trap`, `[4, 4]`, always taking the smaller value returns 2, but the array was fine and the answer is 0.

Starting from the front fails too. On `square-chain`, `[16, 4, 2]`, that walk keeps the 16. Then the 4 is too small, and it returns -1. The answer is 2.

Watch the order of the sieve. If the divisors run upward, the last one to write is not the smallest. In the second example, 30 would become 5 and 12 would become 3, and the result is -1 instead of 2.

### Cost

Each divisor `p` writes on at most `M / p` numbers. Added up over all the divisors, that is O(M log M) time, still close to linear. The walk adds O(n). The table holds one entry for each value up to `M`, so space is O(M).
