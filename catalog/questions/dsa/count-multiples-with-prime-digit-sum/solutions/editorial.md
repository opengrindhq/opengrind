## Walk the multiples

Testing one number is easy: add its digits and check the sum. The trouble is the range, which can hold a billion numbers.

Start with the direct way. Only multiples of `K` can count, so find the first one at or above `A`. Then jump `K` at a time up to `B`. For each multiple, add up its digits. A sum never passes 81, so a short list of primes is enough.

The picture below runs this on the first example, from 20 to 40 with `K` = 5.

<figure data-figure="every-multiple"></figure>

It is correct, because every multiple in the range is tested. But with `K` = 1 and the widest range, there are a billion of them. Each test reads up to `d` digits, where `d` is at most 10. That is O((B − A) / K · d) time and O(1) space, which is too slow.

## Digit counting on remainder and digit sum

Many numbers in the range share most of what we work out about them. To use that, we count them in groups.

First, make the range simpler. It has two ends to watch, and we can get rid of one.

<figure data-figure="take-off"></figure>

In the first example, 4 numbers up to 40 qualify, and 1 up to 19. So the answer is 4 − 1 = 3. We need one function: count the numbers that qualify from 0 up to a bound.

### Cut the numbers up to a bound into pieces

Build a number from its first digit. Call the digits chosen so far a start.

Once a start falls below the bound at some digit, the number can't pass the bound any more. Every later digit is free. So for the bound 32, first digits 0 to 2 each give a whole row of ten numbers. First digit 3 matches the bound, so its row stops at 32.

A shorter number is written with a zero in front, so 8 is 08. Such zeros change neither the digit sum nor the remainder.

The picture counts from 21 to 32 with `K` = 4. Watch what happens when it takes off the numbers below 21: two rows are read, not tested again.

<figure data-figure="walk"></figure>

### What a start needs to remember

Storing counts saves far more on long numbers, because different starts can share one count. Only two facts about a start matter:

- **Its remainder** when divided by `K`. Adding a digit `d` changes it to `(rem * 10 + d) % K`.
- **Its digit sum.** Adding `d` raises it by `d`.

Starts that agree on both, with equally many digits left, are finished by exactly the same digits. The picture shows this for 14 and 50.

<figure data-figure="same-ending"></figure>

So work out the count for one start, and store it under three numbers: digits left, remainder and digit sum. Any later start with the same three reads the stored count. This is called memoization.

With more free digits, a start tries each next digit and asks the same question one place further on. Choosing digits from the left and storing counts like this is called digit DP.

### Why nothing is missed

A number below the bound has exactly one place where it first drops under the bound's digit. That puts it in exactly one piece. The bound itself is in none of them, so it needs its own check at the end. Forget that check, and the range from 1 to 52 with `K` = 4 gives 4 instead of 5, because 52 is lost.

### Cost

There are at most `d` values for the digits left, `K` remainders and about `9d` digit sums. Each stored count tries ten digits. That is O(d² · K) time, and O(d² · K) space for the stored counts. From 1 to a billion with `K` = 1, the code stores 333 counts instead of testing a billion numbers.
