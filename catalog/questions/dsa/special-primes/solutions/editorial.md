## Sieve and mark

A number has to pass two tests here. It must be prime, and it must be a square plus a fourth power.

The simplest way is to ask each number both questions. Is it prime? Try dividing it by 2, 3 and so on, up to its square root. Is it a sum? Take away each fourth power and see whether a square is left. A prime near 500,000 needs about 700 divisions, and there are over 41,000 primes to test. That is O(n × √n) time in the worst case, and each number starts from nothing.

Both questions are easier the other way round. Keep a list with one place for each number up to `n`, and let something else fill it in. We need two such lists.

### First list: which numbers are prime

Once we know 2 is prime, we know that 4, 6, 8 and every later even number is not. So let each prime strike out its multiples. Whatever is left standing is prime. This is called the Sieve of Eratosthenes.

The picture below runs it on the first example, `n = 20`. Watch 4: it is already out, so it has nothing to do.

<figure data-figure="strike-out"></figure>

The walk stops at the square root of `n`. Any number up to `n` that isn't prime has a prime factor no larger than that, and that prime has struck it out.

### Second list: which numbers a pair makes

Don't look for a pair for each number. Go through the pairs, and let each one mark the number it makes.

There are few of them, because fourth powers grow so fast: 1, 16, 81, 256. For `n = 500,000`, B stops at 26 and A at 707. Only about 16,000 pairs fit.

The picture below marks every total up to 20. Watch what happens to 17.

<figure data-figure="mark-sums"></figure>

Two pairs make 17: 16 + 1 and 1 + 16. A mark is either there or not, so the second pair changes nothing.

### Count the overlap

Now each number has two answers waiting. Walk from 2 to `n` and count the numbers that are in both lists.

<figure data-figure="in-both"></figure>

### Why it's correct

The first list keeps every prime up to `n` and nothing else. For the second, a row of pairs ends only when its total passes `n`, and a larger B makes a larger total still. The walk over A ends only when A² + 1 passes `n`, so no larger A fits with any B. So every pair that fits is tried. A number in both lists passes both tests, and the last walk visits each number once.

### Where it goes wrong

**Counting pairs instead of primes.** If you add one for every pair with a prime total, 17 counts twice. For `n = 20` that gives 4, but the answer is 3.

**Leaving out `n` itself.** The limit is included. For `n = 17` the answer is 3, because 17 counts. A list that stops at 16 gives 2.

**Trying only B = 1.** It happens to work for `n = 20`. For `n = 41` it misses 41 = 25 + 16 and gives 4, not 5.

### Cost

A prime `p` strikes out at most `n / p` numbers. Added up over the primes, that is O(n log log n) time, close to a single pass. The pairs are fewer than `n`, and the final count is one pass. The two lists take O(n) space.
