## Pattern

Prefix XOR over odd-or-even flags: store one bit per letter after every position, then compare two stored rows to answer any query.

## Key insight

A part can become a palindrome when half its odd letters, rounded down, is at most k. A letter is odd in the part exactly when its flag differs between the row before the part and the row at its end.

## Questions that lead there

1. Show `question`. The letters may be rearranged first. So does their order in the part matter?
2. What must be true of the letters for some arrangement to read the same both ways?
3. Show `pair-up`, one stage at a time. Which letters have no partner? How many of them does one change settle?
4. So how many changes does a part with three odd letters need? And with four?
5. How would you answer one query with no cleverness? Show `recount`, then step through it. Which letters are read more than once?
6. How many reads is that for 100,000 letters and 100,000 long queries?
7. Do you need the exact counts, or something smaller?
8. Read one more letter. Which flags change? Show `flags`, then step through it.
9. You have the flags before the part and at its end. When is a letter odd in between?
10. Show `compare`, then step through it. In the last query, a goes from odd to even. Why does it still count as odd in the part?
11. How would you keep 26 flags in one integer? Which operation switches a flag, and which finds the flags that differ?
12. What do the filling and one query cost now?

## Traps

- **Paying one change for every odd letter.** Ask what happens to both letters when one odd letter is changed into another. Let them run `two-odd-letters`.
- **Rounding the half up.** Ask which letter needs no partner. Let them run `three-letters`.
- **Stopping one letter short.** Ask which stored row is the first to include the letter at the right end. Let them run `no-changes-allowed`.
- **Forgetting what came before the part.** The row at the end also covers the letters before the part. Ask how to take them out. Let them run `middle-part`.
- **Counting again for every query.** It is correct but too slow. Ask how often one letter may be read. Let them run `random-large`.

## Prerequisites

- What a palindrome is, and counting letters.
- XOR on two integers, bit by bit.
- One pass over a string that stores a value after each position.
