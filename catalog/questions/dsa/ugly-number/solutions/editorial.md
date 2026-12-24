## Trial division up to the square root

We are given `n`, but not the primes that make it. One forbidden prime anywhere inside is enough to say no.

The plain way is to go looking for it. Reject zero and negative numbers first. Then try each divisor from 2 up. If one divides `n` and isn't 2, 3 or 5, the answer is `false`.

The picture below does this for 49. Watch the row of divisors: five of them fail before 7 is found.

<figure data-figure="try-divisors"></figure>

When an allowed divisor fits, divide it out and carry on with the smaller number. Every smaller divisor has already been taken out, so any divisor that fits is a prime.

The search can also stop early. Suppose what is left splits into two factors. One of them is no larger than its square root. So once the divisor passes the square root, what is left is 1 or a prime. Check that last number against 2, 3 and 5 too. The picture below shows it for 84.

<figure data-figure="last-prime"></figure>

### Cost

For `n = 2147483647`, a prime, this tries about 46,000 divisors. That is O(√n) time, and O(1) space. It is fast enough for one number, but nearly all of that work is wasted. We were hunting for the forbidden prime, and the question never asks which one it is.

## Divide out two, three and five

Turn the search around. We don't know which primes might be forbidden, but we know the three that are allowed. Take those out, and see whether anything is left.

Dividing by a prime removes one copy of it and leaves every other prime alone. So divide by 2 for as long as it goes evenly, then by 3, then by 5. The picture below does this for 30. Watch what is left when every box is crossed out.

<figure data-figure="down-to-one"></figure>

Now the same loop on 84, which holds a 7. Watch that `p` stays on 2 for two divisions.

<figure data-figure="left-over"></figure>

### Why it's correct

After the loops, 2, 3 and 5 no longer divide `n`. If what is left is 1, then `n` was made of allowed primes alone. If it is larger than 1, it has a prime factor, and that prime isn't 2, 3 or 5. It was in `n` from the start, so `n` isn't ugly.

Two mistakes come close:

- **Dividing by each prime only once.** With `n = 12`, one 2 and one 3 come out and 2 is left. That gives `false`, but 12 = 2 × 2 × 3 is ugly. It needs a `while`, not an `if`.
- **Skipping the check for zero.** Zero divided by 2 is zero, with no remainder. The first loop would never end.

### Cost

Each division makes `n` at least two times smaller. So there are at most log₂ `n` divisions, which is 30 for any input here. Three more checks end the three loops. That is O(log n) time. Only `n` and the current prime are kept, so it is O(1) space.
