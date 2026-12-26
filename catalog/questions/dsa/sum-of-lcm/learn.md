## Pattern

Group the terms by their gcd with `n`, then add one sum for each divisor of `n`.

## Key insight

The LCM of `i` and `n` is `i` divided by their gcd, times `n`. For one gcd `g`, let `m = n / g`. What is left of the group's numbers is every number from 1 to `m` that shares no factor above 1 with `m`. Those numbers pair up, and each pair adds to `m`. So a group sum needs only their count.

## Questions that lead there

1. Show `question`. How do you find one LCM with no cleverness at all?
2. Step through `try-multiples`. Which `i` needs the most tries, and what would a large prime `n` do?
3. Show `gcd-each`. Why does `4 * 6` count the shared 2 twice, and where do we take it out?
4. Show the first stage of `groups`. Which values of `i` share a colour?
5. Show the next stage. What is left after dividing by the gcd, and which numbers are missing from the first row?
6. Show `pairs`. Why is the partner of a blue number always blue? What do we need to know to get the sum?
7. Show `count-left`. After the multiples of 2 are gone, how many of those still standing does 3 take?
8. Step through `divisor-pairs`. Before each step, ask which numbers turn blue and what the total becomes.
9. Why can the loop stop at the square root of `n`?
10. Show `counted-twice`. At which step does the total go wrong, and why?

## Traps

- **Multiplying without dividing by the gcd.** Ask for the LCM of 2 and 4. Let them run `example-1`: the products add up to 40, and the answer is 24.
- **Adding a square root's group twice.** Ask what the partner of 3 is when n is 9. Let them run `square-trap`: the loop returns 306, and the answer is 279.
- **Halving the group of 1.** Ask what pairs with 1 when the group has one number and m is 1. Let them run `n-one`: rounding down gives 0, and the answer is 1.
- **A 32-bit total.** Ask how large the answer gets for a prime near 2000. Let them run `overflow-trap`: the total wraps to a negative number.

## Prerequisites

- The greatest common divisor, and how to compute it.
- Divisors of a number, and why they come in pairs.
- The prime factors of a number.
