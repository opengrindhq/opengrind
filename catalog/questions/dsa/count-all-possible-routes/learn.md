## Pattern

Counting with dynamic programming, where what happens next depends on two things only: where you are and how much fuel is left.

## Key insight

How a route reached a city makes no difference to what can follow. Each pair of city and fuel left needs one answer, and moves always lead to less fuel, so filling in order of fuel works.

## Questions that lead there

1. Show `question`. You are in the start city. What can a route do next?
2. When does a route that stops where it is count? Does reaching the finish have to end the route?
3. Show `every-route`, then step through it. What does each box stand for, and why do longer routes grow under a green one?
4. At the last step, what do the two orange boxes have in common? What has to grow under each of them?
5. So what do you need to know about a route so far, and what can you forget?
6. How many different pairs of city and fuel left can there be, with 100 cities and 200 fuel?
7. For one pair, which other answers do you add up? Can any of them have the same fuel or more?
8. In what order should you fill the cells, then? Show `fuel-rows`, then step through it.
9. In the row for no fuel, why does only the finish city get a 1?
10. Which cell is the answer?

## Traps

- **Stopping for good at the finish.** Routes may pass through it and come back. Let them run `pass-finish`: this version returns 2, not 4.
- **Forgetting the route with no moves.** When the start is the finish, staying put counts. Let them run `two-cities-no-move`.
- **Counting only routes that burn all the fuel.** Leftover fuel is fine. If only the row for no fuel gives the finish a 1, routes that stop early are lost. Let them run `start-finish-far`.
- **Filling city by city.** With the city loop outside, a cell reads cities that aren't filled yet. Ask which loop must be outside. Let them run `pass-finish`.
- **Taking the modulo only at the end.** In Java and C++ the counts overflow long before that. Let them run `modular-wrap`.

## Prerequisites

- Recursion that tries every choice.
- Filling a table where each cell reads earlier ones.
- Modular arithmetic: the remainder of a sum can be taken as you go.
