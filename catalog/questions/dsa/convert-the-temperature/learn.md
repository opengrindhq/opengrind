## Pattern

Plug one value into fixed formulas.

## Key insight

Each output is one formula of the input, with no loop or search. The only easy way to get it wrong is to change the number before you return it, so keep full precision until the end.

## Questions that lead there

1. How many values come back, and how is each one made from `celsius`?
2. The Kelvin scale starts counting from a different zero than Celsius. What number is added?
3. The Fahrenheit formula has two steps. Which one comes first?
4. If you cut a Fahrenheit result to two decimal places, how far can it drift from the exact value?
5. The checker accepts an error of 10^-5. What does that say about cutting numbers short?

## Traps

- **Rounding the Fahrenheit value.** Ask how many decimal places 13.37 Celsius gives after the conversion. Let them run `odd-cents`.
- **Using 273 for Kelvin.** Ask what the Kelvin value of freezing should be. Let them run `freezing-point`.

## Prerequisites

- Arithmetic with decimal numbers.
- Returning a pair of values as a list.
