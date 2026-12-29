## Pattern

Work out both sides of a change once, a walk from the left and a table from the right. Then settle each change with lookups.

## Key insight

A change can't touch the pieces finished before it. After the cut that ends the changed piece, the string is the old one and a new piece starts. So for each change only one cut has to be found, and the rest is already counted.

## Questions that lead there

1. Show `question`. With nothing changed, where does the first piece stop, and which letter stops it?
2. How would you find the best change with no cleverness at all? Show `every-letter`.
3. How many steps is that for 10,000 letters?
4. Put e at index 4. Which pieces come out the same as before? Show `three-parts`, one stage at a time.
5. After the piece with e is cut, how do the letters left compare with the old string?
6. So which counts could you work out once, before trying any change?
7. How do you find where a piece is cut without reading its letters? Show `next-letter`, then step through it.
8. If you sort one column of that table, which entry is the cut?
9. How does that give the pieces from every index? Show `from-here`, then step through it.
10. The open piece still has a place, and you put in a letter it lacks. What happens to the cut?
11. What if the open piece is already full? Show `change-walk`, then step through it.
12. What if the changed letter is one the piece already holds?

## Traps

- **Changing only the letters that start a piece.** Ask what a change in the middle of a long run does. Let them run `middle-run-trap`.
- **Letting a new letter join a full piece.** It has no place there, so it starts the next piece. Let them run `example-1`.
- **Thinking one change adds at most one piece.** A letter alone between two runs adds two. Let them run `example-2`.
- **Still counting the old letter.** The next letters must be looked up from the index after the change. Let them run `example-3`.

## Prerequisites

- Cutting a string from left to right with a set of the letters seen.
- Filling a table from right to left.
- A bitmask: a set of letters kept as the bits of one number.
