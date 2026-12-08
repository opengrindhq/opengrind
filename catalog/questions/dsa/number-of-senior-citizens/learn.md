## Pattern

Read one field from a fixed-width record, then count the records that pass a test on it.

## Key insight

Each code has the same layout, so the age is always in the same two positions. Once you can point at those positions, the rest is one comparison per code. The boundary matters: the statement counts strictly above 60.

## Questions that lead there

1. In a code like `1111111111F6200`, which positions hold the phone, the gender and the age?
2. Why is the gender letter not a digit, and does it change where the age is?
3. How do you turn two digit characters into one number?
4. The statement says "strictly more than 60". Is a passenger aged 60 counted?
5. If you looked only at the first age digit, which ages would you miss?
6. How many codes do you have to read, and how many times must you look at each one?

## Traps

- **Counting exactly 60.** Ask whether the test is "more than" or "at least". Let them run `exact-sixty`.
- **Only the tens digit.** Ask what the tens digit of 61 is. Let them run `just-sixty-one`.

## Prerequisites

- Slicing fixed positions out of a string.
- Converting digit text to a number.
