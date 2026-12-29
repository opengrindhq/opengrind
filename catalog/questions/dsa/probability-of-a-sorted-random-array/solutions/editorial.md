## Count sorted arrays and divide by all arrays

All M^N arrays are equally likely, so the chance is the number of sorted arrays divided by M^N. The hard part is counting the sorted ones.

The simplest way is to list every array and check each one. For N = 3 and M = 3 that is 27 arrays. For N = 1000 and M = 1000 it is a number with 3,001 digits, so we can't list them. We need to count without listing.

### What fixes a sorted array

A sorted array has no choice of order. Once you know how many copies of each value it has, you can write it down. So we count the ways to split N copies among M values.

The picture below turns three sorted arrays into their copies. Then it draws each one as a row: a star for each copy, and a bar to move on to the next value.

<figure data-figure="copies"></figure>

Every row has N stars and M - 1 bars. Each sorted array gives one row, and each row gives back one sorted array. Counting this way is called stars and bars.

### Count the rows

We can build the rows one star at a time. Say every row with one star is already counted. The picture below puts a second star in every possible place. Watch how often each longer row turns up.

<figure data-figure="add-star"></figure>

In general, star `i` goes into a row of `i - 1` stars and `M - 1` bars. That leaves `M - 1 + i` places. Any of the `i` stars could have been the new one, so each longer row is made `i` times. Multiply by the places, then divide by `i`.

The next picture runs this for N = 3 and M = 3.

<figure data-figure="walk"></figure>

After N stars the count is C(N+M-1, N), the number of ways to choose which N of the N + M - 1 spots hold stars. Here that is 10.

### Divide with remainders

The counts get huge, so we keep only their remainders after dividing by 10^9 + 7. Then plain division breaks: half of a remainder is not the remainder of the half. The picture below shows the way out, with 7 in place of 10^9 + 7.

<figure data-figure="inverse"></figure>

The number that undoes a multiplication is called its modular inverse. It exists here because 10^9 + 7 is prime and larger than every `i` and M.

To find it without a search, use Fermat's little theorem: for a prime P, `a^(P-2)` undoes `a`. The picture's last step does this with 7: 3^5 = 243, which leaves 5. The exponent is about a billion, but squaring again and again gets there in about 30 rounds.

The answer is the count times the inverse of M^N. For 10 / 27 the inverse of 27 is 370370373, and the result is 703703709. The fraction needn't be reduced first, because a shared factor cancels with its own inverse.

### Mistakes that look right

C(M, N) counts arrays with no repeats. For N = 2 and M = 2 it finds only [0, 1], so the chance comes out as 1 / 4 and not 3 / 4.

A table of factorials needs to reach N + M - 1, which can be 1999. One that stops at 1000 fails for N = 1000 and M = 1000.

### Cost

Each case takes N steps, and each step finds one inverse in about 30 rounds. That is O(N log MOD) time per case, where MOD is 10^9 + 7. Only a few numbers are kept, so it is O(1) space.
