## Count every divisor

Try every number `d` from 1 to `n`, and count the ones where `n` leaves no remainder when divided by `d`. Return true when the count is exactly three. This is correct, and with `n` up to 10,000 it is quick. The work is O(n) time and O(1) space, and it does more than the question needs.

## Check the square root is a prime

Divisors come in pairs that multiply to `n`. The only unpaired divisor is the square root, when `n` is a perfect square. So a number has exactly three divisors when it is `p × p` for some prime `p`: the divisors are 1, `p`, and `p × p`.

So find the whole square root of `n` by counting up. If `n` is not a perfect square, or the root is 1 or less, return false. Otherwise test the root for primes by trying divisors from 2 up to one less than the root.

On the first example, `n = 25`:

| Step | Value | Result |
|---|---|---|
| Root of 25 | 5 | 5 × 5 = 25, so it is a perfect square |
| Root at least 2? | 5 | yes |
| Divisors of 5 from 2 to 4 | 2, 3, 4 | none divides 5 |
| Answer | | true |

The root search takes about √n steps, and the prime check on the root takes about as many. The total is O(√n) time and O(1) space.
