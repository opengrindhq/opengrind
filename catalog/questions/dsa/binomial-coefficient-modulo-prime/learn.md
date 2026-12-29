## Pattern

Counting modulo a prime: cancel the fraction, multiply its two halves, then replace the division by a multiplication.

## Key insight

After whole `p`s are dropped, dividing no longer works. But `p` is prime and larger than every factor, so some number undoes the bottom. That number is the bottom multiplied by itself, `p - 2` copies in all.

## Questions that lead there

1. Show `question`. How many groups of 3 are there in 6 items, and what is left over after dividing by 11?
2. Look at item 6 alone. How many groups leave it out? How many take it?
3. Show `triangle`, then step through it. Why can every entry drop whole 11s right away?
4. How many entries is that for 100,000 items, and how many do we want?
5. Write the count as a fraction of factorials. Which factors are both above and below?
6. Show `products`, then step through it. Why is it safe to drop 11s from the top?
7. The top leaves 10 and the bottom is 6. Why can't we divide them?
8. What would a number have to do to undo "times 6"?
9. Show `shuffle` one row at a time. Why does no amount turn up twice in the last row?
10. The first and last rows have the same product. What does that say about ten 6s? So what do nine 6s do?
11. With `p` near a billion, how do we multiply that many copies? Show `bricks`, then step through it.
12. What happens when `r` is 0?

## Traps

- **Dividing the remainders.** Ask what 120 and 12 become after 7s are dropped, and whether the division still means anything. Let them run `divide-trap`.
- **Raising to the power p.** That gives the bottom back, not the number that undoes it. Ask how many copies leave 1. Let them run `example-4`.
- **Starting the top factors one too low.** The top runs from n - k + 1 up to n. Ask which factor comes last. Let them run `example-1`.
- **Overflow.** In a language with 64-bit integers, multiplying all the factors before taking a remainder goes past the limit. Let them run `limit-prime`.

## Prerequisites

- Factorials, and what "choose r of n" means.
- Remainders: adding and multiplying them gives the same remainder as working with the full numbers.
- What a prime number is.
