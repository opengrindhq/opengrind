## Pattern

Prefix XOR over odd-or-even flags: keep one bit per letter for the whole string and for the left piece, and get the right piece from those two.

## Key insight

A letter's left and right counts add up to its count in the whole string. So it is odd on the right exactly when its whole and left flags differ. Moving the cut by one letter flips only one left flag.

## Questions that lead there

1. Show `question`. Which letters are odd in the left piece, and which in the right?
2. Does the order of the letters inside a piece matter?
3. How would you find a cut with no cleverness? Show `recount`, then step through it. How much of the string does each cut read?
4. How many reads is that for 100,000 letters?
5. What changes between one cut and the next?
6. Do you need the exact counts, or something smaller?
7. Read one more letter. Which flags change? Show `flags`, then step through it.
8. A letter is odd in the whole string and odd on the left. What is it on the right? What if it is even in the whole string and odd on the left?
9. Show `compare`, then step through it. Where do the ones in the bottom row come from?
10. In the last step, the number of odd letters on the left goes down. Why?
11. How would you keep 26 flags in one integer? Which operation flips a flag, and which finds the flags that differ?

## Traps

- **Allowing only one odd letter in a piece.** Ask what the statement allows, and whether the piece bc is good. Let them run `strict-breaker`.
- **Checking only the whole string.** Four odd letters or fewer are needed, but not enough. Ask which cut works when the whole string has three. Let them run `odd-mix`.
- **Switching a left flag on but never off.** Ask what a second copy of a letter does to its count in the left piece. Let them run `example-4`.
- **Counting different letters instead of odd ones.** Ask whether a letter that appears twice in a piece counts against it. Let them run `example-4`.
- **Trying an empty piece.** No test here catches it. Ask them to trace the string abcdab by hand, with the cut going one place too far.
- **Counting both pieces again at every cut.** It is correct but too slow. Ask how often one letter may be read. Let them run `large-random`.

## Prerequisites

- Counting letters, and odd and even numbers.
- XOR on two integers, bit by bit.
- One pass over a string that keeps a running value.
