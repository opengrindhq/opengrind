## Measure every prime from 2 up

The closest prime can sit on either side of `n`. Two primes can also tie. So we can't just return the first one we meet.

The simplest way is to walk up from 2 and test every number. A number is prime when nothing from 2 up to its square root divides it. That is enough, because in any pair of factors, one is at most the square root.

For each prime, measure its distance from `n`. A smaller distance replaces what we kept. An equal one joins it. Once the numbers past `n` are farther away than the best, we can stop.

The picture below walks the second example, `n = 6`. Watch the last step, where 7 ties with 5.

<figure data-figure="measure-all"></figure>

It is correct, because no prime that could win is skipped. But nearly all of the work is wasted. For `n = 1,000,000` it tests about a million numbers, and only the last few matter. That is `O(n * sqrt(n))` time and `O(1)` space.

## Scan both ways

Going down from `n`, every step is one farther away. So the first prime we meet is the closest one on that side. Every prime below it is farther, and we never need to look. The same holds going up.

That leaves at most two candidates. Call them `low` and `high`:

1. If `n` is prime, return it. Nothing is closer than distance 0.
2. Step down until a prime, and step up until a prime.
3. Compare `n - low` with `high - n`. Return the closer one, or both when the distances are equal.

The picture below runs this on the last example, `n = 26`. Each crossed-out number shows a number that divides it. Each walk ends at its first green number.

<figure data-figure="walk-out"></figure>

The scan tests 7 numbers here. The walk from 2 tests 28 for the same answer.

### Why both sides are needed

Looking only upward is the tempting shortcut. On `n = 20` it returns 23, which is 3 away. But 19 is only 1 away. The first prime above says nothing about the side below.

One input has no lower side. For `n = 1` there is no prime below, so the walk down must stop before 2. Without that limit it runs into negative numbers and never finds a prime. The answer is then `high`, which is 2.

The order of the answer comes for free: `low` is below `n` and `high` is above it, so `[low, high]` is ascending.

### Cost

Let `g` be the gap between the primes on each side of `n`. We test about `g` numbers, and each test tries divisors up to the square root. That is `O(g * sqrt(n))` time.

Gaps are small in this range. Up to a million, the widest one is 114, between 492,113 and 492,227. Each test tries at most about 1,000 divisors, so the whole scan is quick. It keeps only a few numbers, so it is `O(1)` space.
