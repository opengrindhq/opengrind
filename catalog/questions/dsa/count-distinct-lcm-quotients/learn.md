## Pattern

Turn a count over a huge range into a count of divisors, then find the divisors in pairs up to the square root.

## Key insight

The quotient is `a / gcd(x, a)`, and the gcd can be any divisor of `a` and nothing else. So the answer is how many divisors `a` has, and each one at or below the square root gives its partner for free.

## Questions that lead there

1. Show `question`. For `x = 5`, where does the 60 come from, and what is the quotient?
2. Write `lcm(x, a)` using `gcd(x, a)`. What is left once you divide by `x`?
3. What happens to `gcd(x, 12)` when `x` grows by 12? So how many values of `x` do you need to try? Show `collect`, then step through it.
4. Look at the crossed cells. What do they have in common with an earlier column?
5. Which numbers can be a gcd with 12, and which `x` gives each one? Show `every-divisor`, then step through it.
6. Could two different gcds give the same quotient?
7. You found that 2 divides 16. Which other number do you now know divides it?
8. Can both numbers of a pair be larger than the square root? Show `pairs`, then step through it.
9. What should the count do at `d = 4` when `a` is 16?
10. What is the answer when `a` is 0, and what does your loop do there?

## Traps

- **Counting the square root twice.** Ask what 4 pairs with when the input is 16. Let them run `square-16`.
- **Stopping one short.** A loop that stops when d times d reaches a never tests the root. Let them run `square-four`.
- **Forgetting the partner.** Adding one for each divisor found counts only the small half. Let them run `example-1`.
- **Forgetting that the input can be 0.** The loop never runs, so the count stays at 0. Let them run `example-3`.

## Prerequisites

- The gcd and lcm of two numbers, and how they are linked.
- What it means for one number to divide another.
