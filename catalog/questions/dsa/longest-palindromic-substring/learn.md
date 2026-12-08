## Pattern

Grow outward from the middle. Each candidate is a centre, and the piece grows while both sides keep matching.

## Key insight

A palindrome is fixed by its centre. That centre is either a letter or the gap between two letters, so there are 2n - 1 places to start. Spreading from each one as far as the letters match finds every palindrome.

## Questions that lead there

1. Write the brute force over every piece. How many pieces are there for a long string?
2. Take abba. Is its centre a single letter?
3. From a centre, what do you do when the two sides match? When they stop matching?
4. How many centres does a string of n letters have?
5. Why can you stop spreading from a centre as soon as one pair fails?

## Traps

- **Odd lengths only.** Ask: "What is the centre of abba?" Let them run `even-center-trap`.
- **Only the start of the string.** Ask: "Must the longest palindrome begin at the first letter?" Let them run `best-inside-trap`.
- **Ties.** Ask whether your answer changes when two pieces have the same length. Let them run `ties-doubles`.

## Prerequisites

- Comparing characters at two positions.
- Strings as sequences, and taking a slice of one.
