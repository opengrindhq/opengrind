## Pattern

Greedy: fix the one choice that affects the rest, then settle every other choice by itself.

## Key insight

Once the cut is fixed, each uncut piece fills its own places in the line, whichever way it is turned. So it goes in its larger form. Only the cut piece has to be tried in both forms.

## Questions that lead there

1. Show `question`. What are the separate choices you have to make here?
2. What would you do with no cleverness at all? Show `every-ring`, then step through it. How many rings are there for 50 pieces?
3. Suppose I tell you where the cut is. Show `one-cut` up to the cut. Which letters of the line are now fixed?
4. How many places does the second piece fill as written? And flipped? Does flipping it move any other letter?
5. So which way should it go? Show the other two stages of `one-cut`. Does the same reason hold for every uncut piece?
6. What about the cut piece? Is its larger form always the better one to cut? Show `both-forms`.
7. Now go round the ring the other way. What changes about the pieces, and what were you free to choose already?
8. Show `walk`, then step through it. Before each step, ask which letters of the line come from the cut piece.
9. In the grid, which row holds the answer? What would you return if you had only the top row?
10. How many lines do you build in all, and what does each one cost?

## Traps

- **Reading only in the listed order.** Ask: "What order do the pieces come in when you go round the other way?" Let them run `three-letters-trap`.
- **Turning the cut piece to its larger form too.** Ask which letter follows the z in each form of the first piece. Let them run `example-4`.
- **Leaving the uncut pieces as written.** Ask what flipping one of them would change. Let them run `two-and-three`.
- **Cutting only between pieces.** Ask whether the largest letter is always at the edge of its piece. Let them run `fruit-names`.
- **Losing a letter at the cut.** The two parts of the cut piece must add up to the whole piece. Let them run `keys`.

## Prerequisites

- How two strings of the same length are compared: the first different letter decides.
- Slicing a string into the part before a position and the part from it.
- Reversing a string.
