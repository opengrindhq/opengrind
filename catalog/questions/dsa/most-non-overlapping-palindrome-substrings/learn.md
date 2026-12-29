## Pattern

Interval scheduling on the palindromes of a string: a table says which pieces are palindromes, then we take them by where they end.

## Key insight

The palindrome that ends first leaves the most string free, so taking it never costs a piece later. A piece is a palindrome when its two end letters match and the piece inside is one, so a table filled from the bottom row up settles each piece in one look.

## Questions that lead there

1. Show `question`. Name a piece that is allowed here. Is there a second one that shares no letter with it?
2. Show `long-or-short`, only the string. Which piece would you choose first?
3. Show the longest piece. What is left for a second one?
4. Now choose the piece that ends first. Why does that leave the most room? Show the last stage.
5. How many pieces does a string of 2,000 letters have? What does it cost to read each one letter by letter?
6. Say we know that aba is a palindrome. What more must we check for aabaa?
7. Show `fill` at its start. Which cell holds the piece just inside another? So which row do we fill first?
8. Step through `fill`. Stop where both ends match but the cell turns red. What went wrong inside?
9. Show `scan` at its start. What do all the pieces in one column share?
10. Step to the first piece taken. Someone made another choice of pieces. What happens if we swap our piece in for their first one? Show `swap`.
11. Why are the crossed-out pieces gone for good?
12. Which starts are worth looking at in a column? What sets the earliest one, and what sets the latest?

## Traps

- **Taking the longest piece first.** It can cover two shorter ones. Put up the picture of the long and the short pieces, then let them run `nested-trap`.
- **Letting pieces overlap.** Checking only that a piece ends after the last one, not that it starts after it. Ask which letters cec and the whole word share. Let them run `example-1`.
- **A start one place too late.** The piece is then one letter too short. Ask how many letters lie from start to end, counting both. Let them run `short-palindromes-only`.
- **Filling the top row first.** The inside of a long piece is not settled yet when it is looked up, so the piece is missed. Ask which row the inside is in. Let them run `example-1`.
- **Swapping start and end when reading a column.** That reads the empty half of the grid. Ask which half holds real pieces. Let them run `example-2`.

## Prerequisites

- Checking whether a word reads the same both ways.
- Filling a two-dimensional table in an order where each cell's inputs are ready.
- Saying why a greedy choice is safe, at least informally.
