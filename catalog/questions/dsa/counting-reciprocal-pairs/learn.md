## Pattern

Turn an equation with two unknowns into a fixed product, then count its divisors from the primes.

## Key insight

Call how far x and y go past n the gaps. The two gaps always multiply to n × n, so each divisor of n × n gives exactly one pair. A prime that appears e times in n appears 2 × e times in the square, so a divisor has 2 × e + 1 choices for it. The answer is the product of those choices.

## Questions that lead there

1. Show `question`. For n = 6, can x be 6 or less? Why not?
2. Clear the fractions. What equation do you get?
3. Show `rectangle`, the first three stages. Two strips cover as many squares as the whole rectangle, yet they overlap. What must be true of the corner they miss?
4. Show the last stage. How long are the corner's sides, and what do they multiply to?
5. So how could you find every pair with no cleverness at all? Show `every-gap`, then step through it. Why does d = 6 give a pair that counts once?
6. How many tests is that when n is 10,000?
7. We need how many divisors, not which. Show `choices`, the first stage. What happens to the primes when 12 is squared?
8. Show the next stage. How is a divisor of 144 built, and how many ways are there? Then show the table.
9. Show `factor`, then step through it. Why does each 2 divided out of n add two boxes, not one?
10. The loop stops with 3 left. How do we know that 3 is a prime, and what does it do to the count?
11. Show `strict-bound`. This loop stops one test sooner. Which divisors does it miss, and why?

## Traps

- **Counting the divisors of n.** Ask how many copies of each prime the square has. Let them run `two-trap`, where e + 1 choices give 2 instead of 3.
- **Stopping one test too soon.** Ask what happens when p × p equals what is left of n. Let them run `nine`, then show the last picture.
- **Dropping the prime left over.** Ask what is left of n when the loop stops, and whether it still counts. Let them run `seven-trap`.

## Prerequisites

- Fractions, and clearing them by multiplying both sides.
- Divisors, primes and remainders.
- What a square root is.
