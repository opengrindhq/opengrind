## Pattern

Lay the string over a moved copy of itself, and find the shortest move that agrees with a prefix table (the prefix function of KMP).

## Key insight

If the string is made of blocks, it agrees with itself moved by one block. The longest border gives the shortest such move, `n - border`. The string is a repeat when the border isn't 0 and that move divides the length.

## Questions that lead there

1. Show `question`. Which block is repeated here, and how many times?
2. Take a copy of the string and move it right by one block. What do you see where the two overlap?
3. How long can a block be, if it has to fit at least twice?
4. How would you test every block length? Show `every-block`, then step through it.
5. Stop at the row moved 3 places. Why is it crossed out with no letter compared?
6. In the row that agrees, what are its letters in the string: where do they start, and where do they end? That piece is a border.
7. If you know the longest border, how far was the copy moved?
8. Suppose three letters of a copy matched and the fourth differs. What do you already know about those three letters?
9. Show `one-walk`, then step through it. Stop when the first letter turns blue and ask why it isn't read again.
10. The walk ends with a move. What is left to check? Show `cut-short`, then step through it.
11. What does a border of 0 say about the answer?

## Traps

- **Forgetting the division.** Ask whether a copy that agrees is enough. Let them run `odd-tail`: the shortest move is 2, but the length is 9.
- **Accepting a border of 0.** Ask what the move is when nothing matches. Let them run `lone-letter`.
- **Checking only two halves.** Ask: "What if the block repeats three times?" Let them run `three-copies`.
- **Starting over after a mismatch.** Ask which of the matched letters can still start a match. Let them run `example-4`.
- **Searching the doubled string whole.** Ask: "Which two places in the double always hold the string?" Let them run `near-miss-block`.

## Prerequisites

- Substrings, and comparing them letter by letter.
- Division with a remainder.
- Reading a value from an array that the same loop is filling.
