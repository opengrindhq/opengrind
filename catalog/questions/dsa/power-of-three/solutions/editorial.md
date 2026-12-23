## Repeated division

Every power of three from 3 up is a multiple of three. But so are 6 and 54, and they are not powers of three. One divisibility check isn't enough.

The difference is what else is inside the number. Any number above 1 is a product of primes, the numbers that can't be split further. 81 is 3 × 3 × 3 × 3. 54 is 2 × 3 × 3 × 3, and that 2 spoils it.

Dividing by 3 takes away one 3 and touches nothing else. So keep dividing while `n` is a multiple of three. If `n` was made of threes alone, it ends at 1.

The picture below runs this on 81. Watch the boxes disappear until only 1 is left.

<figure data-figure="all-threes"></figure>

Now the same loop on 54. It takes out every 3, and the 2 stays behind.

<figure data-figure="stuck-on-two"></figure>

### Why it's correct

The loop only ever removes threes, so whatever is left at the end was in `n` from the start. Ending at 1 means nothing else was there. Ending anywhere else means some other prime was. A number such as 10 has no 3 at all, so the loop never runs, and 10 is not 1. The number 1 also skips the loop, and it passes, as it should.

Zero needs its own check first. Zero divided by three is still zero, and zero is a multiple of three, so the loop would never end. The check `n <= 0` rejects it, along with the negative numbers.

### Cost

Each pass makes `n` three times smaller, so this takes O(log n) time. Within 32 bits that is at most 19 divisions. It keeps only `n`, so it is O(1) space.

## Divisor of the largest power

The loop is already fast. A common follow-up asks for an answer with no loop and no recursion.

The input has a limit, and so do the powers of three inside it. The largest is 3^19 = 1,162,261,467. The next one, 3^20, is about 3.5 billion, and a 32-bit integer stops at about 2.1 billion.

A positive number divides 3^19 evenly only when all its primes are found there. All 3^19 has is threes. So its positive divisors are exactly the powers of three from 1 to 3^19, which are all the powers `n` can be. One remainder answers the question.

The picture below puts 81 and 54 under those nineteen threes. Look for a box with no match in the long row.

<figure data-figure="nineteen-threes"></figure>

So return whether `n > 0` and `1162261467 % n == 0`. The sign check comes first for two reasons. Dividing by zero crashes in most languages. And -3 also divides 3^19 evenly, so without the check it would pass.

This works because 3 is prime. The same trick fails for powers of 6: 2 divides every power of 6 from 6 up, yet 2 is not a power of 6.

### Why not a logarithm?

Another way to skip the loop is to take the logarithm of `n` in base three and check that it is an integer. Computers round logarithms. For 243, which is 3^5, the logarithm can come out just under 5, and a true power is rejected. The remainder uses integers only, so nothing is rounded.

### Cost

It takes one comparison and one remainder, whatever `n` is. That is O(1) time and O(1) space.
