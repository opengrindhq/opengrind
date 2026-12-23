## Pattern

Binary search on the answer. There is no list to search, only the range of numbers that could be the root, and a yes-or-no test for each.

## Key insight

A larger number always has a larger square. So "does its square fit in x?" is yes up to the root and no after it. One try in the middle settles a whole side.

## Questions that lead there

1. Show `question`. Which of these numbers is the answer for 12, and why not the next one?
2. If I hand you a number, how can you test it without a square root function?
3. What would you do with no cleverness at all? Show `one-by-one`, then step through it. How many numbers does one try rule out?
4. How many tries is that for the largest x, about two billion?
5. Show `one-change` with the numbers only. Say "fits" or "too big" for each square. How many times does your answer change?
6. Show the two colours, then the last blue. If I tell you one number is too big, what else do you know? And if it fits?
7. So which number should we try first? Show `halve`, then step through it.
8. When the middle fits, may we forget it and look higher? What should we save?
9. When do we know the search is over?

## Traps

- **Rounding to the nearest.** Ask: "The exact root of 7 is about 2.6. Does the square of 3 fit in 7?" Let them run `rounding-trap`.
- **Rounding up.** Searching for the first square that reaches x finds a number that may be too big. Let them run `ceiling-trap`.
- **Returning the last middle.** Ask: "Was the last number you tried one that fit?" Let them trace `example-4`.
- **Treating an equal square as too big.** Ask whether 10 × 10 fits in 100. Let them run `example-3`.
- **Overflow when squaring.** Ask how large the first middle is for the largest x, and how large its square is. Let them run `largest-input`.

## Prerequisites

- Binary search in a sorted list.
- Integer division, for a middle that is rounded down.
- The largest value a 32-bit integer can hold.
