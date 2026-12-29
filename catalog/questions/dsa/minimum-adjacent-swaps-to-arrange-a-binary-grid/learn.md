## Pattern

Fill the places in order, the most demanding one first, and give each the nearest item that is good enough. This is a greedy choice, with adjacent swaps as the cost.

## Key insight

Only the zeros at the right end of a row matter, so each row becomes one number. A row good enough for one place is good enough for every place below it. So the nearest row that fits is always a safe choice, and the cheapest.

## Questions that lead there

1. Show `question`. Which cells must hold a zero at the end, and which may hold anything?
2. What would trying every order of the rows cost?
3. Show `needs` at its first stage. How many zeros must the top row end with? And the row under it?
4. Step on to the last stage. If a row is good enough for one place, what about the places below it?
5. So what do we need to know about each row? Show `count`, then step through it.
6. Why do the zeros further left in a row not help?
7. Which place should we fill first, and why that one?
8. Two rows are good enough for the top place. Which one do we bring up, and could the other have been better? Show `nearest`, then step through it.
9. Show `place`, then step through it. Before each step, ask which row will be chosen and how many swaps it takes.
10. What happens to the rows that the chosen row passes?
11. Show `stuck`. When can we say that no order works?

## Traps

- **Exchanging two far rows in one go.** Ask where the old top row stands after real swaps of neighbours. Let them run `trap-direct-swap`, then show the trade picture.
- **Taking the row with the most zeros.** It works, but it can cost more. Let them run `example-4`: it gives 6, and the answer is 5.
- **Asking for exactly the needed number of zeros.** A row with more is fine too. Let them run `all-zero-grid`, where this gives -1.
- **Counting every zero in the row.** Only the zeros after the last 1 help. Let them run `example-2`, where this gives 0.

## Prerequisites

- Reading a grid by row and column.
- Removing an item from a list and putting it back at another position.
