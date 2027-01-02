## Test every divisor

The product can be enormous. Ten thousand numbers near 1,000 multiply to about 30,000 digits, which no ordinary integer can hold.

But we never need the product. When a prime divides a product, it divides at least one of the numbers in it. And a prime that divides one of the numbers divides the product too. So break up each number by itself, and put the primes you find in a set. A set keeps one copy of each value, so a shared prime counts once.

To break up a number, test 2, then 3, then 4, and so on. Divide by each one for as long as it works. The picture below does this for `nums = [12, 9, 20, 7]`. Watch how many tests fail.

<figure data-figure="test-divisors"></figure>

Every divisor that works is a prime. A number like 4 never works, because every 2 has been divided out before we reach it.

Look at the last row. To learn that 7 is prime, we tested every number up to 7. For 997 that is 996 tests, and a second 997 costs the same again. With `n` numbers up to `M`, the time is O(n × M), about 10 million tests here. The space is small: the set, and the pieces of one number.

## Fill a table of smallest primes, then split

The failed tests are the waste. If we knew one prime of each number in advance, every division would work.

So fill a table once, up to the largest number. It has one box for each number, for the smallest prime that divides it. At first each number holds itself. Then take p = 2, 3, 4 and so on. If p still holds itself, no smaller prime divides it, so p is prime. Write p under every multiple of p that still holds itself.

<figure data-figure="fill-table"></figure>

Two shortcuts are safe:

- **Start at p × p.** A smaller multiple of p is p × k with k below p. Any prime of k is smaller than p and divides the multiple too. So its box is already filled.
- **Stop once p × p passes the end.** A number that isn't prime has a prime no larger than its square root. So every such number has been marked by then.

Filling a table by crossing off multiples like this is called a sieve.

Now a number breaks up with no failed tests. Read its box to get a prime, divide that prime out, and read the box of what is left. Stop at 1. The picture below splits all four numbers this way.

<figure data-figure="split-by-table"></figure>

The number 20 takes two reads, where testing divisors took six tests. The 7 takes one, instead of six.

### Why it's correct

Each box holds a prime that really divides its number, so nothing wrong enters the set. We go on until only 1 is left, so no prime is missed. That includes a large prime left over at the end, such as the 5 in 20.

The easy mistake is to stop filling one prime too early. The loop must include the square root itself. On `nums = [7, 49]`, a loop that ends before 7 never marks 49.

<figure data-figure="stop-too-soon"></figure>

That version returns 2, but the answer is 1.

### Cost

Filling the table takes O(M log log M) time, which is close to M. Each division at least halves the number, so one number takes O(log M) steps. The total is O(n log M + M log log M). The table has one box for every number up to `M`, so the space is O(M). Here that is about 1,000 boxes.
