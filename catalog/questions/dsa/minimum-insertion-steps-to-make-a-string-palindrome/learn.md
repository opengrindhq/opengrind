## Pattern

Interval dynamic programming: a table with a cell for every piece of the string, filled so that each piece comes after the shorter pieces inside it.

## Key insight

Look at the two end letters of a piece. If they match, they are partners already, so the cost is the cost of the piece between them. If they differ, one end needs an inserted partner. Try both ends: 1 plus the cheaper of the two pieces left. Each cell reads only the row below and the cell to its left, so the table fills from the bottom row up, left to right.

## Questions that lead there

1. Show `question`. What must be true of the first and last letters of a palindrome? Is it true here?
2. Show `two-partners` with only the string. Which single insertion would fix the ends? Is there another one?
3. Step through `two-partners`. After each way, which letters still need work?
4. Can we tell which way is cheaper? If not, what can we do?
5. What if the two ends match? Which piece is left, and what did it cost?
6. Show `every-choice`, then step through it. At each step, ask whether the ends match and what the piece needs. Which piece is solved twice?
7. How many different pieces does a string of 500 letters have? So what is worth writing down?
8. Show `table`, then step through it. Before each step, ask which cells it reads and what the new value will be.
9. Which cell is the whole string? Why must the bottom row be filled first?

## Traps

- **Always giving the partner to the left end.** Ask: "Would a partner for the other end have been cheaper?" Let them run `needs-one-letter`.
- **Keeping only neighbouring letters.** Ask: "Can the letters that pair up have a letter between them that doesn't?" Let them run `gap-palindrome`.
- **Paying when the ends match.** Ask what a string of two equal letters needs. Let them run `two-same`.
- **Filling the top row first.** Ask which cells the top right cell needs, and whether they are filled yet. Let them run `example-2` and check each cell against the table.

## Prerequisites

- A palindrome: a string that reads the same forwards and backwards.
- Recursion, and why a repeated question is worth remembering.
- Two nested loops, and a table built row by row.
