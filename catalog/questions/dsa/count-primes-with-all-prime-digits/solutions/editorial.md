## Test every number in the range

A number has to pass two checks: it is prime, and each of its digits is 2, 3, 5 or 7. No formula lists the numbers that pass both, so we have to look at them.

The simplest way walks each range from `left` to `right`. To check that `n` is prime, divide it by 2, then 3, and so on up to `n - 1`. If nothing divides it, look at its digits.

The picture below does this for 50 to 80. Watch 59 and 71: each has only one bad digit, and that is enough.

<figure data-figure="two-checks"></figure>

Two near-misses fail here. If we check only the first digit, 59, 71 and 79 are counted too. If we accept the digit 1, 71 is counted. But 1 is not prime, so it is not a prime digit.

This is correct but slow. A prime near 8000 takes almost 8,000 divisions. One query over the full range takes about 3.8 million, and 100 such queries repeat them all. That is O(T × N²) time for `T` queries and a largest right end of `N`. The space is O(1), apart from the answer.

## Decide every number once, then subtract

Whether a number qualifies doesn't depend on the query. So decide it once for every number up to 8000, before reading any query.

Even that one pass can skip the divisions. Once we know that 2 is prime, we know that 4, 6, 8 and every later even number is not. So let each prime strike out its multiples. The picture below does this for the first thirty numbers, then checks the digits.

<figure data-figure="strike-out"></figure>

This is called the Sieve of Eratosthenes.

Now each query is a count over a finished list. Walking the range again could still take 8,000 steps for each query. Instead, keep a running total: `prefix[n]` is how many numbers from 1 to `n` qualify. The picture below fills in the first ten.

<figure data-figure="running-total"></figure>

Two of these totals answer any query. The next picture does it for 50 to 80.

<figure data-figure="subtract"></figure>

So the answer is `prefix[right] - prefix[left - 1]`. Counts kept this way are called prefix sums.

### Why it's correct

Only a multiple of a smaller prime is struck out, so no prime is lost. A number that isn't prime has a prime factor no larger than its square root, and that prime strikes it out. The root of 8000 is a little over 89, so 89 is the last prime we need.

The total at `right` counts every qualifying number up to `right`. The total at `left - 1` counts the ones that are too small. Take those away, and only the numbers in the range are left.

### Where it goes wrong

Both ends of a range count. The picture below asks for 23 to 23, and takes away the wrong total first.

<figure data-figure="left-end"></figure>

When `left` is 1, the total to take away is `prefix[0]`. It is 0, so the table needs a place for 0.

### Cost

Striking out takes O(N log log N) time, which is close to a single pass. One more pass checks the digits, at most four for each number, and fills in the totals. Then each query is one subtraction. That is O(N log log N + T) time in all, with `N` fixed at 8000.

The two tables take O(N) space. That is the price of never testing a number twice.
