## Pattern

A walk from the left over pieces of different lengths, where the first characters of a piece say which one it is and how far to jump.

## Key insight

One or two characters settle the piece. A G stands alone. After an opening bracket, the next character tells an empty pair from the al piece. The piece's length then gives the start of the next one.

## Questions that lead there

1. Show `question`. How would you split this command into pieces by eye?
2. How many characters does each kind of piece use?
3. Suppose we moved two characters for every bracket. Where would we land after starting on an al piece?
4. Show `tell-apart` with only the pieces. How many characters must you read before you know which piece you have?
5. Show the first character. Which piece is settled now, and which two are not?
6. Show the second character. What does it tell you besides the letters to write?
7. Which position certainly starts a piece? Once you know that piece, where does the next one start?
8. Show `walk`, then step through it. Before each step, ask what gets written and where the pointer goes next.
9. The l at position 3 is crossed out. Why does the walk never need to look at it?
10. The code reads one character past an opening bracket. Can that ever run off the end of the command?

## Traps

- **Moving two for every bracket.** Ask: "How long is the al piece? Where does a jump of two land?" Let them run `lone-al`.
- **Removing the brackets.** Ask what an empty pair should become, and what is left of it here. Let them run `parens-trap`.
- **Decoding only the empty pairs.** Ask what happens to the brackets around al. Let them run `missed-al-trap`.

## Prerequisites

- Reading a character of a string by its position.
- A loop that can move forward by more than one position.
- Building a string by adding to its end.
