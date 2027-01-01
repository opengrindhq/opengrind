## Pattern

Precomputation: work out one value for each column in a first pass, then use it in a second pass.

## Key insight

Every -1 in a column takes the same value. Find that value once, by reading the column to the bottom, before filling any cell.

## Questions that lead there

1. Show `question`. Where does the 3 that replaces the first -1 come from?
2. With no cleverness at all, how would you fill one -1?
3. Show `reread`, then step through it. What happens at the second -1 of column 1?
4. Can two -1s in the same column need different values?
5. So what could you work out about each column before filling anything?
6. What should each column's largest start at, and why is that safe here?
7. Show `find-largest`, then step through it. When is the number under a column final?
8. Show `fill`, then step through it. How much work does each -1 take now?
9. Could one pass do both jobs? Let them guess, then show `too-early` and step through it.
10. What do the two passes cost in time, and what is stored besides the copy?

## Traps

- **Filling in the same pass.** A -1 above its column's largest value gets one that is too small. Ask: "Which cells of this column have you read?" Let them run `example-2`.
- **Taking the row's largest.** Ask which line the -1 must look along. Let them run `row-max-trap`.
- **One largest for the whole matrix.** Each column needs a number of its own. Let them run `duplicate-column`.
- **Starting the largest at 0 and treating 0 as "nothing found".** A 0 is a real value, and it can be a column's largest. Let them run `one-zero-column`.

## Prerequisites

- Loops inside loops over the rows and columns of a grid.
- Keeping the largest value seen so far.
