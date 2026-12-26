## Pattern

Counting with a product of free choices, where one part has a cap.

## Key insight

A district's code is fixed, and everything after it is a free choice, so those choices multiply. The districts have a cap: each needs a two-digit code of its own, and k digits make only k × k codes.

## Questions that lead there

1. Show `question`. Which parts of a registration number can change?
2. How would you count with no cleverness at all? How many numbers would you write out at the largest limits?
3. Keep one district code fixed. How many series can follow it?
4. The four-digit number has four places. What does each new place do to the count? Show `one-district`, then step through it.
5. Why do we multiply the series by the four-digit numbers, and not add them?
6. Now there are five districts and two digits. Can each district get a code? Show `hand-out-codes`, then step through it.
7. Could two districts ever issue the same number? Could any arrangement of codes give more?
8. What if there are more codes than districts?

## Traps

- **Forgetting the cap.** Ask what happens when there are more districts than codes. Let them run `cap-trap`, then step through the picture titled "Counting a code for every district".
- **Counting digits as codes.** Ask how many two-digit codes three digits can make. Let them run `code-count-trap`, then step through the picture titled "Taking the digits for the codes".
- **Throwing out codes that start with zero.** The code 00 is allowed. Ask what the only digit 0 can make, and let them run `zero-only`.

## Prerequisites

- Multiplying the number of choices when no choice limits another.
- Powers: the same number of choices for each of several places.
