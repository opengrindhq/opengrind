## Pattern

A hash map that files each piece under its first number, then one walk along the array with no choices in it.

## Key insight

No number repeats, so at most one piece can begin at any position of `arr`. Each step is forced: find that piece, compare all its numbers with `arr`, and move past it. There is never a choice to undo.

## Questions that lead there

1. Show `question`. Which order of the pieces spells out `arr`? How did you find it?
2. Show `every-order`, then step through it. How many orders do ten pieces have?
3. Go back to order two. What did we know before joining the rest?
4. Which pieces could go at position 0? Could there ever be two?
5. After a piece is placed, where must the next one begin? What do you know about it?
6. You need that piece without searching them all. What would you keep, and under which key?
7. Show `map`, then step through it. The pieces hold the same numbers as `arr`. Why is the answer still false?
8. Show `walk`, then step through it. Why do we never go back to try another piece?
9. The map gave you a piece. What do you know about it, and what must you still check? Show `length-only` and step to the end.
10. The walk reached the end of `arr`. Could a piece be left over?

## Traps

- **Comparing only which numbers appear.** Ask: "Does it matter where the numbers stand inside a piece?" Let them run `same-numbers-wrong-order`.
- **Moving past a piece without comparing it.** Ask: "The first number is right. What about the others?" Let them run `piece-length-jump`.
- **Expecting every lookup to find a piece.** Ask: "What if no piece starts with this number?" Let them run `no-first-match`.

## Prerequisites

- Hash maps: storing a value under a key and looking it up.
- Comparing part of a list with another list.
