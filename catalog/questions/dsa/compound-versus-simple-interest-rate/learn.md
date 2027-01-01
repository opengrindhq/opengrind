## Pattern

Turn the description into one formula, then solve it backwards for the unknown.

## Key insight

The two ways differ only by the interest on the first year's interest. That is `r` percent of `r` percent of the principal: `r × r` parts out of 10,000. So the rate is a square root.

## Questions that lead there

1. Show `question`. What is lent, what are we told, and what do we have to find?
2. Suppose the rate is 10 percent on 5000. What does each way charge in the first year? And in the second?
3. The rate is a whole number from 1 to 100. How could you find it with no formula at all? Show `try-rates`, then step through it.
4. The extra at 2 percent is 2, and at 4 percent it is 8. What happened to it when the rate doubled?
5. In the second year, what does compound interest charge for that simple interest doesn't?
6. Show `by-parts` up to the first year's interest. If the rate is `r`, how many of the 100 columns is that?
7. Compound interest charges `r` percent on that strip. What shape is that piece? Show the extra.
8. How many of the 10,000 parts is 72 out of 5000? Step to the count.
9. A square holds that many parts. How long is its side, and what does the side tell you?
10. In code, which do you do first, multiply by 10000 or divide by the principal?

## Traps

- **Treating the gap as plain interest.** Ask: "If the rate doubles, does the gap double?" Let them run `rate-75-sixteen`, where 100 times the difference over the principal gives 56.
- **Using 100 instead of 10000.** The root comes out ten times too small. Let them run `example-3`, which then returns 10.
- **Dividing first in whole numbers.** The quotient is 0 whenever the difference is smaller than the principal. Let them run `example-1`.
- **Cutting off decimals.** Taking the root of the plain fraction, multiplying by 100 and cutting gives 6, not 7, on `rate-7-ten-thousand`. Ask what a computer does with a number just below 7.
- **Overflow in C++ or Java.** Multiplying by 10000 in a 32-bit integer breaks `rate-100-million`. Ask how large the product can get.

## Prerequisites

- Percentages, and a percentage of a percentage.
- Square roots.
- Whole-number division and its rounding.
