## Search the multiples of n

One least common multiple (LCM) is easy to find. Doing it `n` times is where the work grows.

Every common multiple of `i` and `n` is in the list `n`, `2n`, `3n` and so on. So walk that list, and stop at the first number that `i` divides. The picture below does this for `n = 6`. Watch how many multiples each `i` crosses out.

<figure data-figure="try-multiples"></figure>

The first hit is the LCM because the list goes up. The search always ends, since `i` divides `i * n`. But when `n` is a large prime, nearly every `i` needs `i` tries. That is O(n^2) time and O(1) space.

## Gcd for each term

The search can go. The gcd of `i` and `n` is the largest number that divides both. The product `i * n` holds it twice, and a common multiple needs it once. So the LCM is `i * n / gcd(i, n)`.

<figure data-figure="gcd-each"></figure>

Each gcd takes O(log n) steps, so this is O(n log n) time and O(1) space. At these limits it is fast enough, and it is a fine first answer.

## Group by gcd over divisors

The loop above still visits every `i`. Many of them share the same gcd, and those can be added together. The picture below groups the terms for `n = 9`.

<figure data-figure="groups"></figure>

Take one gcd, `g`, and let `m = n / g`. Dividing its values of `i` by `g` leaves the numbers from 1 to `m` that share no factor above 1 with `m`. Call their sum the group sum of `m`. As `g` goes through the divisors of `n`, so does `m`. So the answer is `n` times the group sums of all divisors of `n`.

A group sum needs no list, because its numbers pair up.

<figure data-figure="pairs"></figure>

So for `m` above 1, the group sum is `m` times how many numbers are in the group, divided by 2. For `m = 2` the number 1 is its own partner, and the rule still gives 1. For `m = 1` there is no such pair: the group is just the number 1, so its sum is 1.

Now count the group. The picture below does it for 12.

<figure data-figure="count-left"></figure>

This count is called Euler's totient of `m`. Each prime `p` that divides `m` takes away one in every `p` of the numbers still standing.

What remains is to find the divisors. They come in pairs, `d` and `n / d`, so testing `d` up to the square root of `n` finds them all.

<figure data-figure="divisor-pairs"></figure>

### Why it is correct

Every `i` has exactly one gcd with `n`, so it lands in exactly one group. Every divisor is found once, so every group is added once.

That is what the usual slip breaks. In a perfect square, the square root is its own partner.

<figure data-figure="counted-twice"></figure>

The other slip is the size of the total. For `n = 2003` the answer is 4,016,023,012, which is above the 32-bit limit. C++ and Java need a 64-bit total.

### Cost

Finding the divisors takes about `sqrt(n)` tests. Each divisor then needs its totient, which takes at most `sqrt(n)` more. So the time is O(sqrt(n) times the number of divisors), and the space is O(1). For `n = 10000`, that is 100 tests and 25 group sums, not 10,000 gcds.
