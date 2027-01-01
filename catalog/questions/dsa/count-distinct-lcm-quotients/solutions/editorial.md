## Try every x and collect the quotients

There are 10^18 values of `x`, far too many to try. We need to see why most of them repeat.

Start by simplifying the quotient. For `a` at least 1, `lcm(x, a) = x × a / gcd(x, a)`. Divide by `x`, and `x` leaves the top:

`lcm(x, a) / x = a / gcd(x, a)`

So only the gcd matters. Adding `a` to `x` doesn't change it: a number that divides `a` divides `x + a` exactly when it divides `x`. The gcds for `x` from 1 to `a` then repeat forever.

So try `x` from 1 to `a`, and keep each quotient in a set. The picture below does this for `a = 12`. Watch the crossed cells: each has a gcd we met before.

<figure data-figure="collect"></figure>

When `a` is 0, every quotient is 0, so the answer is 1. All three approaches return it before their loop.

A gcd takes up to O(log a) steps, so this is O(a log a) time. The set holds one entry for each different quotient. With `a` at 10^10, the loop is far too slow.

## Test every number up to a

Twelve values of `x` gave only six quotients, because the gcd row held only six different numbers. So count the gcds instead.

Which numbers can be a gcd of `x` and `a`? It must divide `a`. And every divisor `d` of `a` does appear: take `x = d`, and the gcd is `d` itself. No divisor is larger than 10^10, so that `x` is always in range.

Two different gcds also give two different quotients, since `a / d` shrinks as `d` grows. So **the answer is the number of divisors of `a`**.

The picture below tests each `d` from 1 to 12. The number under it is what the division leaves over.

<figure data-figure="every-divisor"></figure>

This needs no gcd and no set. It is O(a) time and O(1) space, but 10^10 divisions are still too many.

## Count divisors in pairs up to the square root

In the last picture, 2 divided 12, and so did 12 / 2 = 6. We tested both, but the first told us about the second.

Divisors come in pairs that multiply to `a`. The two can't both be above the square root of `a`, or their product would pass `a`. So every pair has one number at or below the root, and testing up to there finds them all.

The picture below counts the divisors of 16. Blue marks the number tested and its partner. Watch how far down the grid the partners are, and what happens at 4.

<figure data-figure="pairs"></figure>

Four tests were enough. The three rows beside the brace were never tested, yet 8 and 16 were counted.

### The trap at a perfect square

At `d = 4` the partner is `16 / 4 = 4`, the same number. Adding two there returns 6 for 16, but the answer is 5. So add one when the partner equals `d`.

The loop must still reach the root. Stopping at `d * d < a` skips 4 and returns 4.

### Cost

The loop runs while `d * d <= a`, so it makes about √a tests. For 10^10 that is 100,000. Each is one division, so this is O(√a) time. Only a few numbers are stored, so it is O(1) space.
