## Try every candidate up to each value

Adding up divisors is easy. Finding them is the work, because a number doesn't tell you what divides it.

The plain way is to ask. For each value, test every number from 1 up to the value. Keep the ones that leave no remainder. If there are exactly four, add their sum.

The picture below runs this on the first example. Each row holds the candidates for one value, and each step tests a whole row.

<figure data-figure="every-candidate"></figure>

Nothing is missed, because a divisor is never bigger than its number. But most tests find nothing. With 10,000 values near 100,000, that is about a billion tests.

For `n` values up to `m`, the time is O(n × m). The space is O(k), for `k` divisors kept at once.

## Find divisors in pairs, up to the square root

Divisors come in pairs. If 2 divides 10, then 10 ÷ 2 = 5 divides it too. So one test can find two divisors.

It also tells us when to stop. Two numbers above the square root multiply to more than the value. So every pair has one number at or below the root, and testing up to there finds them all.

In the picture below, watch how much of each row is never tested.

<figure data-figure="partners"></figure>

The trap is a perfect square. In 9 = 3 × 3, the number 3 is its own partner, so it counts once. Count it twice and 9 seems to have four divisors. On `[4, 9, 25]` that mistake returns 61, and the answer is 0.

Each value takes at most 316 tests, since 316 × 316 is just under 100,000. That is O(n × √m) time and O(1) space. It passes here, but every value still starts from nothing, even one we have seen before.

## Fill a divisor table once with a sieve

So far we took a number and asked what divides it. Turn the question around: take a divisor `d` and ask which numbers it divides.

That needs no testing. The numbers that 3 divides are 3, 6, 9 and so on, each 3 apart. We can jump straight to them.

So make two tables with an entry for each number up to the largest value. One holds how many divisors the number has, the other their sum. For each `d`, visit its multiples, add 1 to the count and `d` to the sum. Filling a table by jumping through multiples is called a sieve.

Watch the jumps get longer in the picture below. The blank cells are never visited.

<figure data-figure="by-divisor"></figure>

Now each value in the list is one look. If its count is four, add its sum. A value that appears twice is added twice.

<figure data-figure="look-up"></figure>

### Why it's correct

A number gets `d` added exactly when it is a multiple of `d`, which is when `d` divides it. Every `d` up to the largest value has its turn once. So each count and each sum includes every divisor, once.

Don't stop `d` at the square root here. The tables add only `d`, not its partner, so the big divisors would be missing. On `[15]` that returns 0 instead of 24.

### Cost

The jumps take m/1 + m/2 + … + m/m steps, which grows like m log m. For a largest value of 100,000 that is about 1.17 million steps, done once. The looks add one step per value. So the time is O(m log m + n), and the two tables take O(m) space.

Which to choose? The sieve wins when the list is long. For a few big values, finding pairs does less work and needs no tables.
