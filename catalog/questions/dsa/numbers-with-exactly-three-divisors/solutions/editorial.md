## Count every divisor

`n` can be a billion, and almost none of those numbers belong in the answer. The hard part is knowing which ones are worth looking at.

The simplest way looks at all of them. For each number `k`, divide it by every number from 1 to `k` and list the ones that leave nothing over. Keep `k` when the list has three.

The picture below does this for `n = 10`. Watch the middle divisor in the two green rows.

<figure data-figure="every-number"></figure>

It is correct, but it does about n² ÷ 2 divisions. That is O(n²) time. For a billion numbers it would never finish. Each list has at most about 2√k divisors, so the space is O(√n).

## Sieve the primes and square them

Turn the question around. Don't ask how many divisors each number has. Ask what a number with three divisors must look like.

Every divisor has a partner: the two multiply to the number. The picture below joins partners with arrows, for 12, 25 and 16. Watch which divisor is left alone.

<figure data-figure="partners"></figure>

Three is odd, so one divisor must be its own partner. The number is therefore some `p × p`. Its three divisors are 1, `p` and `p × p`, so nothing else may divide `p`. That means `p` is prime.

So the answer is the square of every prime `p` with `p × p ≤ n`. For a billion, `p` goes only up to 31,622.

### Finding the primes

First raise `limit` while the next square still fits in `n`. Then walk `p` from 2 to `limit`.

When a number is still standing, it is prime. Keep its square, and strike out its multiples, because `p` divides them. This is the Sieve of Eratosthenes. The picture below runs it on `n = 120`.

<figure data-figure="walk"></figure>

The strikes can start at `p × p`. A smaller multiple of `p` is `p` times something smaller, so a smaller prime has already struck it out.

### Why it's correct

Any number that isn't prime has a prime factor smaller than itself, and that prime strikes it out before the walk gets there. So the numbers still standing are exactly the primes.

A prime's square is divided only by 1, `p` and `p × p`, so everything we keep has three divisors. Every number with three divisors is such a square, so none is missed. `p` only grows, so the squares come out in order.

### Where it goes wrong

**Stopping one short.** When `n` is itself the square of a prime, `p × p` is equal to `n`, and it counts. The picture below shows a version that tests `<` where it needs `≤`, on `n = 49`.

<figure data-figure="one-short"></figure>

**Squaring every number.** 16 is 4 × 4, but it has five divisors. For `n = 30` this mistake returns 4, 9, 16 and 25, and the answer is 4, 9 and 25.

**Starting at 1.** 1 × 1 is 1, which has one divisor. Worse, every number is a multiple of 1, so 1 strikes out all the others. For `n = 4` this returns only 1, and the answer is 4.

### Cost

Finding `limit` takes √n steps. Each prime `p` then strikes out at most `limit ÷ p` numbers. Added up over the primes, that is O(√n log log n) time, hardly more than one pass over the roots. The list of flags takes O(√n) space.
