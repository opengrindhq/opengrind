## Pattern

Reduce a walk to its net change on each axis, then build the answer from those two numbers.

## Key insight

Opposite moves undo each other wherever they stand. What is left is the exact set of letters every shortest route must use, so only their order can be chosen, and letter order is smallest.

## Questions that lead there

1. Show `question`. Where do these moves end?
2. With no cleverness, how would you find a shortest route to that cell? Show `spread`, then step through it.
3. Why is the first route to reach the finish also the smallest one in letter order?
4. The finish could be 100,000 steps away. About how many cells would the search check?
5. Show `walk` at its start. Which letters change x, and which change y?
6. Step through `walk`. What does the first W do to the E before it? Does the N between them matter?
7. At the finish, which letters must every route there have, and how many of each?
8. Can a shortest route have any other letter?
9. Every shortest route has the same letters, then. Which order of them comes first? Show `lay`, then step through it.
10. What should come back when the walk ends where it began?

## Traps

- **Writing N before E.** People say north, east, south, west. Ask which of `NNEE` and `EENN` comes first. Let them run `north-east-square`.
- **Writing W before S.** E and W feel like a pair, and so do N and S. Let them run `example-2`, which needs both S and W.
- **Mixing up the sign.** W takes 1 from x and S takes 1 from y. Let them run `single-west`.
- **Ordering the given letters without removing any.** The result reaches the cell but is too long. Let them run `north-south-cancel`.
- **Trying the four letters in another order in the search.** The route is still shortest, but may not be the smallest. Let them run `north-east-square` with N tried first.

## Prerequisites

- Looping over the characters of a string.
- Coordinates on a grid, with negative values.
- Comparing two strings letter by letter.
