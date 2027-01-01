## Pattern

XOR as a sum that undoes itself: compare where you are with where you want to be, and the difference is the move.

## Key insight

Flipping cell `k`, either way, XORs `k` into the decoded value. So the cell to flip is the value XOR the secret.

## Questions that lead there

1. Show `question`. Which cells show heads, and what does this board decode to?
2. How many different moves are there, counting "flip nothing"? How would you find the right one with no cleverness at all?
3. Show `every-flip`, then step through it. How many coins does each try read, and how many of them changed?
4. A coin turns from tails to heads. What happens to the XOR?
5. A coin turns from heads to tails. How do you take a number out of an XOR?
6. Show `flip-digits`, then step through it. Which digits of the value change at each flip?
7. You have the value and you want the secret. Which digits must the cell's number have?
8. Show `read-once`, then step through it. Before the last step, ask for the cell to flip.
9. Could the number you get be larger than 63? Why is there always a cell for it?
10. What does a difference of zero mean, and what should you return then?

## Traps

- **Returning 0 when nothing needs to change.** Ask: "Cell 0 shows heads, all else is tails, and the secret is 0. What do you return?" Let them run `corner-already-right`.
- **Flipping the cell whose number is the secret.** That works only when the board decodes to 0. Let them run `example-1`.
- **Subtracting instead of XORing.** The difference `secret - value` is not the number that changes the right digits. Let them run `example-1`.
- **Looking only for a coin that shows tails.** A heads coin can be the one to flip, because taking a number out is also an XOR. Let them run `example-3`.
- **Numbering down the columns.** The number is `r * 8 + c`, not `c * 8 + r`. Let them run `example-1`.

## Prerequisites

- XOR on binary digits: equal digits give 0, different digits give 1.
- Walking a grid by row and column, and numbering its cells.
