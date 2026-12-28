## Pattern

Count what is left after each prime of n removes its share, instead of checking every number.

## Key insight

A number shares a factor with n only if some prime of n divides it. Each prime p of n removes exactly one p-th of the numbers still standing, whatever earlier primes removed.

## Questions that lead there

1. Show `question`. Why is 5 green, and why is 8 not?
2. How would you count them with no cleverness at all? Show `check-each`, then step through it.
3. Look at the crossed-out numbers. Which primes divide them, and how do those primes relate to 12?
4. How many checks is that when n is a billion?
5. Now n is 45. How many numbers up to 45 are multiples of 3? Show `same-share` at its first stage.
6. How many of the numbers left are multiples of 5? Why isn't it 9? Let them guess, then show the next two stages.
7. So what does each prime do to the count, even when others went first?
8. How do we find the primes of n without trying every number up to n? Show `take-out`, then step through it.
9. 3 goes into 45 twice. Why does the count change only once?
10. When the loop stops with 5 left, how do we know 5 is prime?

## Traps

- **Forgetting the prime left over.** The loop can end while one prime is still in what is left. Ask what is left of 10 after the 2 comes out. Let them run `leftover-prime-trap`: the answer is 4, and this code returns 5.
- **Removing once per division.** A repeated prime has the same multiples each time. Let them run `eight`: the answer is 4, and this code returns 1.
- **Taking each share from n, not from what still stands.** Numbers that are multiples of two primes go twice. Let them run `example-4`: the answer is 24, and this code returns 21.
- **Stopping one short.** The loop must still run when p times p equals what is left. Let them run `square-of-seven`: the answer is 42, and this code returns 48.

## Prerequisites

- Remainders, and what it means for one number to divide another.
- What a prime is, and that every number above 1 splits into primes.
- The greatest common divisor of two numbers.
