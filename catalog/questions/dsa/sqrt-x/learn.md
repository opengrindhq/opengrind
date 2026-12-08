## Pattern

Searching for the answer over a range of possible answers, by testing each guess against a rule.

## Key insight

The square of a guess grows as the guess grows. So "does the square fit in x?" is true up to some point and false after it. Finding that point finds the root.

## Questions that lead there

1. If you had a guess, how would you check whether it is the right root?
2. Does a bigger guess make its square bigger, smaller or the same?
3. When you test a guess that fits, what should you remember before you look higher?
4. Can you rule out half of the remaining guesses after one test?

## Traps

- **Rounding to the nearest.** Ask: "The task says round down. What does rounding to the nearest do to a fraction above one half?" Let them run `rounding-trap`.
- **Rounding up.** Ask whether the smallest square that reaches x is ever too big. Let them run `ceiling-trap`.
- **Overflow when squaring.** Ask what a fixed-width integer does with a square near the top of its range. Let them run `largest-input`.

## Prerequisites

- Searching a sorted range by testing the middle.
- Why multiplying a number by itself can overflow a fixed-width integer.
