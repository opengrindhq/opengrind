## Pattern

Try every cut in the string, and answer each one from two flags that were worked out in advance, one from each side.

## Key insight

A cut is the place where the 1s end and the 0s begin. Once it is fixed, nothing is left to choose: every 0 on its left and every 1 on its right must go. A cut works when no two of those characters are neighbours. One pass from each side writes that down for every cut.

## Questions that lead there

1. Show the question picture. What can the finished string look like?
2. Pick a place where the 1s end and the 0s begin, and call it the cut. Which characters must go?
3. When does a cut fail?
4. How many cuts are there? Show the every-cut picture, then step through it. Why does cut 1 fail?
5. How much work is that for 10,000 characters? What gets read again and again?
6. When the cut moves one character to the right, which new pair of neighbours could cause trouble on the left? Show the from-left picture, then step through it.
7. What would the same pass look for from the other end? Show the from-right picture, then step through it. Why does the flag for cut 0 stay false?
8. With both flags written, how do you test one cut? Show the find-cut picture, then step through it.
9. What if two neighbours that must go have the cut between them? What do they look like?
10. When can you be sure the answer is false? Show the no-cut picture, then step through it.

## Traps

- **Saying false at the first 0 before a 1.** One removal may fix it. Let them run `zero-one-zero-trap`.
- **Trying only the two ends.** The only cuts that work may be in the middle. Let them run `ends-only-trap`.
- **Checking only the right side.** Three neighbouring 0s can't all go. Let them run `zeros-stacked-trap`.
- **Leaving out both ends.** The string 01 has only one cut in the middle, and it fails. Let them run `zero-then-one`.
- **Looking for neighbouring 1s on the left.** The 1s on the left stay, so they may be neighbours. Let them run `ones-then-zeros`.

## Prerequisites

- Reading a string by index.
- Filling a list from either end.
