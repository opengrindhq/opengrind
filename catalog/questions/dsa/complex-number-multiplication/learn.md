## Pattern

Read two numbers out of their text, do the algebra on the parts, and write the answer back in the same form.

## Key insight

Multiply the two numbers as if they were binomials, then replace the squared letter with minus one. The real part and the imaginary part of the product then come from four small products.

## Questions that lead there

1. What does each string hold, and how would you separate the real part from the imaginary part?
2. Multiply (a + bi) by (c + di) with ordinary algebra. Which terms have i in them?
3. What is the value of i times i? What does that do to the term where it appears?
4. After that, which terms add into the real part, and which into the imaginary part?
5. How must a negative imaginary part look in the output?

## Traps

- **Keeping the sign of the squared term.** Ask: "What is i times i, and what sign does the term carry afterwards?" Let them run `sign-trap`.
- **Assuming one-digit parts.** Ask where the plus sign sits when a real part has two digits. Let them run `one-digit-trap`.

## Prerequisites

- Expanding products of two sums.
- Splitting a string on a separator and reading integers from it.
