## Pattern

Walk a range by a fixed step and apply a formula to each value, with care for how it rounds.

## Key insight

Rounding down means the largest whole degree that is not above the exact value. Below zero, that is the degree further from zero. Floor division gives it in one step, but cutting the fraction off does not.

## Questions that lead there

1. Show `question`. Which Fahrenheit values are in this range, and how do you know when to stop?
2. What does the formula give for 36? Which whole number is that, rounded down?
3. What does it give for 1? It is a little below -17. Which whole number is just below it?
4. How could you find that whole degree with no division at all? Show `count-degrees`, then step through it.
5. Why is it right to stop at the first degree that is too big?
6. The count starts again for every value. What single operation says how many nines fit in the product?
7. Before showing it: 38 and 26 are both six degrees from 32. Will their Celsius answers be the same size? Show `round-down`, then step through it.
8. What does your language do when it divides a negative number and something is left over? Show `cut-fraction`, then step through it.
9. Which single test would you write to catch that mistake?

## Traps

- **Cutting toward zero.** Ask what 30°F gives, and on which side of -1.1 the answer lies. Let them run `below-freezing`.
- **Dividing before multiplying.** Ask what is lost when 168 / 9 is rounded before the 5 is applied. Let them run `mid-range`.
- **Leaving out the last value.** Ask whether 110 belongs when the range is 100 to 110 by 10. Let them run `hundred-ladder`.
- **Rounding to the nearest degree.** Ask whether 1.7 rounded down is 1 or 2. Let them run `example-4`.

## Prerequisites

- A loop that goes up by a fixed step.
- Division with something left over, and negative numbers.
- Joining numbers into a string.
