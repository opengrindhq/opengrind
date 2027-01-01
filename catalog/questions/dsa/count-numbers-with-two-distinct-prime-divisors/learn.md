## Pattern

A sieve that counts: let each prime add one to all of its multiples, rather than factoring each number on its own.

## Key insight

We know where a prime's multiples are without dividing: every `p`-th number. Each prime adds to a number's count once, however often it divides it, so the final count is the number of different primes. A number whose count is still 0 when the walk reaches it is prime.

## Questions that lead there

1. Show `question`. Which primes divide 12? Does 12 count? Does 4?
2. How would you find the different primes of one number, with no cleverness at all? When can you stop trying divisors?
3. You divide 10 by 2 and 5 is left. What do you know about that 5?
4. Show `one-by-one`, then step through it. How many blue cells does 8 get, and why not three?
5. Look along the row for 3. Could you have filled it without testing any number?
6. So which way round would you fill the grid? What would you keep for each number, if not the cells?
7. Show `by-prime` and step to 3. Its count was still 0 when the walk reached it. What does that tell you about 3?
8. Step to 4. Should 4 add to the counts of its multiples? What would go wrong if it did?
9. Step to the end. What do you count now? What count would 30 end with, and should it be in?

## Traps

- **Counting the same prime twice.** Ask how many different primes divide 9. Let them run `prime-square-trap`.
- **Starting at the square of the prime.** Ask which primes should add to 6, and where 3 starts. Let them run `example-1`.
- **Letting every number add.** Ask what 4 would add to its own count. Let them run `prime-square-trap`.
- **Forgetting what is left after the divisors.** When factoring 6, only 2 is tried. Ask where 3 comes from. Let them run `six`.
- **Testing for at least two.** Ask for the primes of 30. Let them run `example-2`.

## Prerequisites

- What a prime, a divisor and a multiple are.
- An array with one count for each number.
- Nested loops, where the inner one moves in steps of `p`.
