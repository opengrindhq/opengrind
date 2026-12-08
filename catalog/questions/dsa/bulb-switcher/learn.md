## Pattern

Count how many numbers in a range have a property that is easy to test one by one, then find a shortcut that counts them without testing each one.

## Key insight

Bulb b is flipped once for each divisor of b. Divisors pair up: d with b divided by d. An odd count needs a divisor that pairs with itself, and that happens only when b is a perfect square. So the bulbs left on are the perfect squares up to n, and there are as many of them as the whole part of the square root of n.

## Questions that lead there

1. Which rounds flip bulb 12? How many is that?
2. Each flip corresponds to a divisor. When do divisors pair up into two different numbers, and when does one divisor pair with itself?
3. What does an odd flip count say about the final state of the bulb?
4. Which bulbs up to n have an odd number of divisors?
5. How many perfect squares are there up to n, and how can you count them without a loop?

## Traps

- **Rounding the root to the nearest whole number.** Ask how many squares fit under 8 when its root is about 2.8. Let them run `just-short`.
- **Stopping one short of n.** Ask what happens to bulb n when n is itself a square. Let them run `perfect-edge`.

## Prerequisites

- Divisors and how they pair up.
- Square roots of whole numbers and rounding them down.
