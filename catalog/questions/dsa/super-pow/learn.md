## Pattern

Modular exponentiation: work out a power with a huge exponent by reading the exponent's digits, and keep only remainders.

## Key insight

One more digit makes the exponent ten times as big, plus that digit. So the new power is ten old results multiplied together, times that many new copies of the base.

## Questions that lead there

1. Show `question`. What exponent do these digits spell? What do we have to return?
2. How would you work out a small power, such as 10 to the power 6, by hand?
3. The product keeps growing. What part of it can we throw away, and why is that safe? Show `one-copy`, then step through it.
4. How many multiplications would a 2,000 digit exponent need this way?
5. After reading the digit 2, the exponent is 2. The next digit is 6. How do you get from 2 to 26?
6. So how many copies of the base do we need now, and which of them have we already multiplied? Show `copies-in-tens`, one part at a time.
7. How do you write the new result using the old result? Show `read-digits`, then step through it.
8. What should happen when the digit is 0?
9. How much work does each digit take? And 2,000 of them?

## Traps

- **Skipping a digit 0.** It adds no new copies, but it still makes the exponent ten times as big. Ask what is different between 26 and 260. Let them run `trap-last-digit-zero`.
- **Shrinking the exponent by whole 1140s.** Ask what the idea answers when nothing is left of the exponent, and whether a power of 7 can leave that. Let them run `trap-totient-seven`, then show the picture titled "Shrinking the exponent, on a base of seven". The base in `trap-totient-191` fails the same way.
- **Squaring the base before reducing it.** In C++ or Java the largest base squared overflows a 32-bit integer. Let them run `value-limits-top-base-long`.

## Prerequisites

- Remainders, and why you can take the remainder after every multiplication.
- Place value: adding a digit on the right makes a number ten times as big, plus that digit.
- Fast powers by repeated squaring. It helps, but the powers here are small enough for a plain loop.
