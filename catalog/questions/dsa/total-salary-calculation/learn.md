## Pattern

Exact arithmetic in a smaller unit: count in hundredths so nothing has a fraction, then round once at the end.

## Key insight

One percent of a unit is one hundredth, so any percentage of a whole basic amount is a whole number of hundredths. The percentages add up to 159, so the exact total is 159 times the basic amount plus 100 times the allowance. Adding 50 before dividing by 100 carries one more unit only when the leftover is 50 or more. That is rounding to the nearest, with a tie going up.

## Questions that lead there

1. Show `question`. For a basic amount of 1000 and grade A, what is the total?
2. What allowance does a small `a` get? And a digit?
3. Keep the pictures away for now. What percentage of the basic amount is left once every percentage is added and taken off?
4. Work out 11% of 150. What is awkward about that number?
5. In what unit would 11% of 150 be a whole number? Is that true for any basic amount? Then show `parts` and step through it.
6. How do you turn the grade allowance into the same unit?
7. Divide the hundredths by 100 and keep the whole part. Which leftovers does that round the wrong way?
8. What could you add to every leftover, so that only those carry one more unit? Then show `leftovers` and step through it.
9. Show `one-sum` and step through it. Before each step, ask what the orange leftover will be.
10. What does Python's `round` do with 1938.5? Show `half-even`, then step through it.

## Traps

- **Python's round on a tie.** Ask: "What should a total halfway between two whole numbers become?" Let them run `tie-rounds-up`. The three examples don't catch this one.
- **Cutting off the fraction.** Turning the total into a whole number with no rounding drops every leftover. Let them run `single-unit-c`, where 1301 is wrong and 1302 is right.
- **Rounding each part.** Rounding every percentage before adding can move the total by one. Let them run `half-basic-b`, where 1579 is wrong and 1580 is right.
- **Treating a small letter as a grade.** Ask: "Which characters have their own allowance?" Let them run `lowercase-grade`.

## Prerequisites

- Percentages of a number.
- Division that keeps only the whole part, such as `250 // 100` in Python.
- An `if` with more than two cases.
