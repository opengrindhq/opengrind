## Pattern

Turn a number from one scale into another: multiply for the size of a degree, then add for the start.

## Key insight

Two scales differ in the size of a degree and in the number they give to freezing water. The size needs a multiplication, and the start needs an addition. Kelvin degrees are as big as Celsius ones, so Kelvin needs only the addition. Return both numbers as they come out.

## Questions that lead there

1. Show `question`. The three thermometers show the same warmth. Which two numbers are missing, and in what order are they returned?
2. At what number does water freeze on each scale? Show `scales` at its first step, then step to where water boils.
3. How many degrees does Celsius count between the two marks, and how many does Kelvin count? So what does Kelvin need? Step once more.
4. Fahrenheit counts 180 for the same climb. How big is one Celsius degree in Fahrenheit degrees? Step to the end of `scales`.
5. The 32 is a number of Fahrenheit degrees. Should it be added before or after multiplying by 1.8?
6. Work out both answers for 25. Show `climb`, then step through it.
7. How many decimal places can the Fahrenheit number have when the input has two? Try 13.37.
8. The checker accepts an error of 0.00001. What happens to a number rounded to two places? Show `cut-short`, then step through it.

## Traps

- **Adding 32 before multiplying.** Ask what 0 Celsius gives: 57.6 instead of 32. Let them run `freezing-point`.
- **Rounding the Fahrenheit number.** Ask how many decimal places 13.37 Celsius gives after the conversion. Let them run `odd-cents`.
- **Using 273 for Kelvin.** Ask what the Kelvin number of freezing water is. Let them run `freezing-point`.

## Prerequisites

- Arithmetic with decimal numbers.
- Returning a pair of numbers as a list.
