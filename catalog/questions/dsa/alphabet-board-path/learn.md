## Pattern

Moving on a grid by row and column gaps, with one turn placed on a square that exists.

## Key insight

The shortest trip between two letters is the rows between them plus the columns between them, in either order. The order only decides where the route turns, and only `z` has a missing square there.

## Questions that lead there

1. Show `question`. Where is the cursor after the first `!`, and where does the next trip start?
2. How would you find a shortest trip to the next letter if you couldn't work out where it is? Show `spread`, then step through it.
3. In `spread`, why do the blue squares get checked in the order they were found?
4. We know the order of the letters. How do you get the row and the column of a letter from its place in the alphabet?
5. How many rows and columns does one key cross? So what is the least number of moves between two letters?
6. Does it matter whether you do the rows or the columns first? Show `missing-square`, then step through it.
7. Which other turn would have worked on the way to `z`?
8. What about leaving `z`? Which key can come first?
9. Now put the two rules together. Show `walk`, then step through it.
10. What should happen when the same letter comes twice?

## Traps

- **Always going up or down first.** Ask which square the route turns on when the next letter is z. Let them run `b-then-z`.
- **Always going sideways first.** Ask what sits to the right of z. Let them run `zebra`.
- **Measuring every trip from the start.** Ask where the cursor is after the first letter is added. Let them run `g-then-b`.
- **Adding nothing when the cursor doesn't move.** A repeated letter still needs its own press. Let them run `double-z`.

## Prerequisites

- Rows and columns of a grid.
- Integer division and remainder.
- Breadth-first search, for the first approach only.
