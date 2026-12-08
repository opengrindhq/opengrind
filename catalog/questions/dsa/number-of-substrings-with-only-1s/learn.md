## Pattern

One pass over the string, carrying a count that grows on a 1 and resets on a 0.

## Key insight

Every substring of 1s ends at some position. At a 1, the substrings that end there are exactly as many as the 1s in the current run. Add that number at each position and the total comes out right.

## Questions that lead there

1. How many substrings does a single 1 hold?
2. Take `11`. Which of its substrings end at the second character?
3. Now take `111`. How many of its substrings end at the last character?
4. What should happen to that count when you reach a 0?
5. So what do you add at each position, and what do you carry from one position to the next?

## Traps

- **Summing the run lengths.** Ask how many substrings a run of two 1s holds. Let them run `runs-of-two`.
- **Forgetting the modulo.** Ask what the answer is for a string of one hundred thousand 1s. Let them run `all-ones-max`.
- **Forgetting to reset on a 0.** Ask what the count should be after a 0. Let them run `one-then-zero`.

## Prerequisites

- Reading a string one character at a time.
- Keeping a running total.
- Using a modulus to keep a number in range.
