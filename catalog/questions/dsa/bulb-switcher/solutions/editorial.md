## Count the flips of each bulb

Bulb b is flipped once in every round whose number divides b. So its final state depends on how many divisors b has. A bulb starts off, so it ends on exactly when that count is odd.

Count the divisors of each bulb by trial division, up to the square root of the bulb. That is O(√b) work per bulb, so O(n × √n) time for all n bulbs, and O(1) space. It is correct, but at n near a billion it is far too slow.

## Only perfect squares

Divisors of b come in pairs: d and b divided by d. The pairs are different numbers, so the count is even, unless one divisor pairs with itself. That happens exactly when d times d equals b, which means b is a perfect square. A perfect square has an odd count of divisors, so only perfect squares end on.

The answer is the number of perfect squares from 1 to n, which is the whole part of the square root of n. This is O(1) time and O(1) space. The square root is taken as a floating-point number and then checked against its two neighbours, so rounding cannot land one step off.

## Walkthrough on n = 10

| Bulb | Divisors | Divisor count | Ends on |
|---|---|---|---|
| 1 | 1 | 1 | yes |
| 2 | 1, 2 | 2 | no |
| 3 | 1, 3 | 2 | no |
| 4 | 1, 2, 4 | 3 | yes |
| 5 | 1, 5 | 2 | no |
| 6 | 1, 2, 3, 6 | 4 | no |
| 7 | 1, 7 | 2 | no |
| 8 | 1, 2, 4, 8 | 4 | no |
| 9 | 1, 3, 9 | 3 | yes |
| 10 | 1, 2, 5, 10 | 4 | no |

Bulbs 1, 4 and 9 end on. The square root of 10 is about 3.16, and its whole part is 3. The answer is 3.
