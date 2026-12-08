## Pattern

Read a number one digit at a time, keeping a running product and a running sum.

## Key insight

The last digit of a number is its remainder after division by ten. Dividing by ten then removes that digit and leaves the rest of the number. The two running totals start at their identity values: 1 for the product, because multiplying by 1 changes nothing, and 0 for the sum.

## Questions that lead there

1. How would you find the last digit of a number?
2. What is left of the number once that digit is removed?
3. What should the product be before any digit has been multiplied in?
4. What does a single zero digit do to a product?
5. When does the loop stop?

## Traps

- **Starting the product at zero.** Ask what any number multiplied by zero gives. Let them run `one`.
- **Skipping the zeros.** Ask what a zero digit does to a product. Let them run `zero-middle`.
- **Stopping one digit early.** Ask which digit is still in the number when the loop ends. Let them run `two-digits`.

## Prerequisites

- Integer division and the remainder operator.
- Loops that run until a condition stops being true.
