## Write out every number and count its ones

One number is easy: read its digits and count the 1s. The hard part is that `n` can be a billion.

The simplest way is to read every number from 0 to `n` and add up the counts. The picture below does this for `n` = 9.

<figure data-figure="one-by-one"></figure>

It is correct, because no number is skipped. But a number up to `n` has O(log n) digits, so this takes O(n log n) time. It needs O(log n) space to hold one written number. For a billion, that is far too slow. We need to count many 1s at once, without reading the numbers.

## Count the ones one place at a time

Look at one place only, such as the tens. As the numbers go up, the digit there runs through 0 to 9, then starts again. Call that one round.

For a place worth `place` (1, 10, 100 and so on), a round is `place × 10` numbers long. Exactly `place` of them have a 1 there. In the tens place, 0 to 99 is a round, and 10 to 19 are its ten numbers with a 1.

So we can count rounds instead of numbers. The digits of `n` above the place say how many rounds are complete. For `n` = 213, the tens place has 2 complete rounds: 0 to 99 and 100 to 199. They add 2 × 10 = 20.

The round that starts at 200 is not complete. The digit of `n` in the place tells us what it adds, as the picture below shows. Step through its three cases.

<figure data-figure="last-round"></figure>

- **Digit 0:** `n` stops before the numbers with a 1. Add 0.
- **Digit 1:** `n` stops among them. Add the digits below, plus one.
- **Digit above 1:** `n` is past them. Add all `place` of them.

Now do this for each place of `n` and add the results. The next picture runs it on `n` = 102, whose three digits meet all three cases. Watch the tinted numbers: each step counts all of them with one short sum.

<figure data-figure="walk"></figure>

### Why nothing is missed

Every written 1 sits in exactly one place of one number. We visit each place once, and there we count each number with a 1 once. So 11 is counted twice, at the units and at the tens, which is what the question asks.

The easy mistake is to forget the `+ 1` when the digit is 1. The digits below start at 0, not 1, so there is one more number than their value. On `n` = 1 that mistake returns 0, but the answer is 1.

Counting this way, by the value of each digit's place, is often called digit counting. It is a close relative of digit DP, which builds the numbers digit by digit under a limit.

### Cost

The loop runs once for each digit of `n`, at most ten times here. Each pass is a few sums, so this is O(log n) time. Only a few numbers are stored, so it is O(1) space.

The answer fits in 32 bits, but `place` does not. For `n` = 10⁹, the last pass works out 10¹⁰, so C++ and Java need a 64-bit integer for it.
