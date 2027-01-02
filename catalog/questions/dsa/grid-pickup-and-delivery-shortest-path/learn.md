## Pattern

Two legs with different rules: a breadth-first search for the free leg, then a row-by-row sweep for the leg that only goes down or right.

## Key insight

Every loaded route from P to D has the same length, the row gap plus the column gap. So the second leg only asks whether one is open.

## Questions that lead there

1. Show `question`. What changes once the drone holds the package?
2. Does the route of the first leg affect the second leg? So what can we do with the two answers?
3. How would you find the fewest steps with no cleverness? Show `every-route`, then step through it.
4. Which work is repeated there? What do we really need to know about each cell?
5. Show `count-outward`, then step through it. Why is the first number a cell gets its smallest?
6. What does it mean if P never gets a number?
7. Now the loaded leg. Show `same-length` up to the first route, and ask for the length of another route before showing it.
8. So what is left to find out about the second leg?
9. A cell is open. From which two cells could a loaded drone enter it? Show `sweep-loaded`, then step through it.
10. Show `four-way-mistake`. Which step is not allowed?

## Traps

- **Using all four moves for both legs.** Ask which moves are left once the package is on board. Let them run `detour-trap`.
- **Adding the gaps without checking for a route.** Ask what happens if a wall runs between P and D. Let them run `blocked-second-leg`.
- **Skipping the sweep and taking the gaps without their sign.** A D above or left of P then looks reachable. Let them run `example-2`.
- **Taking the newest waiting cell, not the oldest.** The first number a cell gets is then not always its smallest. Let them run `open-field`.

## Prerequisites

- Reading a grid by row and column, and checking its edges.
- A queue: first in, first out.
- Breadth-first search on a small graph helps, but the lesson builds it.
