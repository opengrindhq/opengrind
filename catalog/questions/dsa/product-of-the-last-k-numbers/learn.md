## Pattern

Store running results once, so that a window's answer is a single calculation from two of them.

## Key insight

The product of the last k numbers is the product of everything so far divided by the product of everything before those k numbers. A zero breaks the division, so the running products restart at each zero. A window that reaches back past the last zero includes it, and its product is 0.

## Questions that lead there

1. Each query multiplies k numbers. How much work is that across 40,000 calls?
2. If you keep a running product from the start, how could two entries give a window?
3. What happens to the running products once a zero is added? Can you divide by them?
4. So what should happen to the list when a zero arrives?
5. How do you tell that a window reaches past the last zero?

## Traps

- **No restart at zero.** Ask what dividing by a running product of 0 does. Let them run `zero-reset-trap`.
- **Windows that stop short of a zero.** Ask whether the answer changes for a window that holds the zero and one that does not. Let them run `tail-after-zero`.
- **All ones.** A stream of 1s is a good check that the division is not off by one. Let them run `all-ones`.

## Prerequisites

- Running totals and how a difference of two totals gives a window.
- Why division is exact here: every product in a window divides the running product evenly.
