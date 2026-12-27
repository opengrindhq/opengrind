## Pattern

Dynamic programming on a grid: each cell keeps a count for each direction, built from its neighbour's count. Then two cells' counts settle a whole square.

## Key insight

Two opposite corners touch all four sides of a square. The top-left corner's right and down counts cover the top and left sides. The bottom-right corner's left and up counts cover the other two. If all four counts are at least the side, the square is bordered.

## Questions that lead there

1. Show `question`. Which cells of a square have to be ones? What about the ones inside?
2. How would you find the largest square with no cleverness at all? Show `read-every-edge`, then step through it.
3. If side 3 fails from a corner, can side 5 still work from the same corner? Why?
4. Which cells does that approach read again and again?
5. Stand on the top-left corner of a square. Which two of its sides can you see from there? Show `two-corners` up to the top-left corner.
6. Where would you stand to see the other two sides? Show the rest of `two-corners`.
7. If you know how many ones go left from the cell beside you, what is your own count? What if you hold `0`?
8. Show `left-and-up`, then step through it. Why does it start at the top left?
9. Where must the right and down counts start? What does the smaller of the two tell you? Show `right-and-down`.
10. From one corner, which side should you try first, and when can you stop? Show `opposite-corner`, then step through it.
11. The answer is a number of cells. What do you return if the best side is 3?

## Traps

- **Checking only that the opposite corner is a one.** Ask: "Which cells on the bottom side did you check?" Let them run `bottom-gap-trap`.
- **Using the opposite corner's right and down counts.** Those look away from the square. Ask which way its two sides lie, then let them run `solid-two`.
- **Growing a side and stopping at the first failure.** A larger square has a different edge, so it may still work. Let them run `ring-in-middle`.
- **Asking for ones inside too.** That finds the largest solid square, which is another question. Let them run `example-2`.
- **Returning the side.** The answer counts cells, so square it. Let them run `example-1`.

## Prerequisites

- Grids as lists of rows, and walking them forwards and backwards.
- Finding the last row and column of a square from its first row, first column and side.
