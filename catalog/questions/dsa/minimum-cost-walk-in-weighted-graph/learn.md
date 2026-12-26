## Pattern

Union-find that keeps one value for each group: here, the AND of all the link weights in a piece of the network.

## Key insight

AND only clears bits, so one more link never makes a walk cost more. The cheapest walk can use every link in its piece, so each piece has one cost.

## Questions that lead there

1. Show `question`. Can a walk use a link twice? Can it leave the direct route and come back?
2. Show `detour`. What does the direct route from 0 to 2 cost?
3. The third link leads nowhere useful. What happens to the cost if the walk goes there and back? Now step through it.
4. Can using one more link ever make the cost bigger? Why not?
5. So which links should the cheapest walk use? Which links can it never use?
6. How would you answer one query, with no cleverness at all? Show `each-query`, then step through it.
7. Which rows of the grid are the same? What was repeated?
8. What single number would you keep for each piece, so that no query searches again?
9. When a link joins two pieces, what is the cost of the new piece? Show `merge`, then step through it.
10. What if both ends of a link are already in one piece? Can you ignore that link?
11. How does a query tell that no walk exists? Show `answer`, then step through it.

## Traps

- **Taking the lightest link.** Ask: "Is the AND of two weights always one of those weights?" Let them run `lightest-trap`.
- **Following only the direct route.** Ask: "Can a walk go off the route to another link and come back?" Let them run `detour-trap`.
- **Skipping a link whose ends are already in one piece.** Ask: "It joins nothing new, but can a walk use it?" Let them run `example-4`.
- **Losing the cost of the piece that is merged.** Ask: "Whose links can a walk use after the merge?" Let them run `chain-of-six`.
- **Starting the kept cost at 0.** Ask: "What is 0 AND any weight?" Let them run `single-link`.

## Prerequisites

- Bitwise AND, and reading a small number in binary.
- What it means for two stations to be linked through others.
- Union-find helps, but the lesson builds it from parents and roots.
