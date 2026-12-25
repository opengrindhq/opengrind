## Pattern

Running totals taken from each other, with a rule that gives each total from one number. The far number is reached by fast doubling.

## Key insight

The total of `fib(0)` through `fib(k)` is always `fib(k+2) - 1`, because each step adds the same number to both sides. So a range needs only two numbers. Each can be reached in about 30 jumps, because two neighbours give the numbers at twice their position.

## Questions that lead there

1. Show `question`. Which numbers do we add for `n = 3` and `m = 5`?
2. How would you do it with no cleverness at all? Show `walk`, then step through it.
3. How many steps is that when `m` is a billion?
4. Show `one-less` and take four steps. Compare each running total with the green number. What do you see?
5. Why must that hold at the next step too? Step to the end.
6. The total up to `m` holds too much. What do you take away? Show `subtract`, then step through it.
7. What is left when both totals are one less than a number? Which two numbers do we need?
8. Walking to those two numbers is still slow. If you hold two neighbours, what can you work out from them? Show `from-a-pair`, one stage at a time.
9. Each jump doubles the position. How do you get to an odd position?
10. Show `double`, then step through it. What do the bits decide?
11. How many jumps does a position near a billion need?

## Traps

- **Keeping the numbers before n.** Ask what the total up to m starts from. Let them run `start-two-trap`.
- **Off by one on the second number.** The total before n ends at n − 1, so two places on is n + 1. Let them run `example-1` with fib(n) instead.
- **A negative result.** After taking remainders, the first number can be the smaller one. In C++, Java and JavaScript, let them run `max-single`.
- **Overflow in a jump.** Ask how big a product of two remainders can get. Let them run `wrap-small` with 32-bit products.
- **Walking to m.** The answer is right, but it takes too long. Let them run `full-range`.

## Prerequisites

- Fibonacci numbers, and that each is the sum of the two before it.
- Remainders: taking one after each addition or multiplication doesn't change the final remainder.
- Reading a number in bits.
