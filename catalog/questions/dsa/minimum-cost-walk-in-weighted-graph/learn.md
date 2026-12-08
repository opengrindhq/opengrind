## Pattern

Grouping stations into pieces, then keeping one summary value per piece that combines every link in it.

## Key insight

A walk can go back and forth, so it can use every link in the piece of stations it can reach. The cheapest walk is therefore the AND of all the link weights in that piece. AND only clears bits, so adding links never raises the cost. One value per piece is enough, and the pieces merge as links are added.

## Questions that lead there

1. Can a walk use a link more than once? Can it leave the shortest route and come back?
2. If a walk starts at `s`, which links could it reach and use?
3. If every link in a piece can be used, which walk is cheapest?
4. Does adding a link to a piece ever raise the cost of its cheapest walk? Why not?
5. How do you tell whether two stations are in the same piece?
6. When two pieces join, what must you keep from each of them?

## Traps

- **Taking the lightest link.** Ask: "Is the AND of two weights always one of those weights?" Let them run `lightest-trap`.
- **Following one route only.** Ask: "Can a walk go off the route to a cheap link and come back?" Let them run `detour-trap`.

## Prerequisites

- Graphs as lists of neighbours, and what a connected piece is.
- Union-find: joining sets and finding a set's representative.
- Bitwise AND, and that AND of an empty set of weights is all bits set.
