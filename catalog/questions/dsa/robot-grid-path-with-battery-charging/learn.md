## Pattern

Cheapest-first search on a grid (Dijkstra's algorithm), where a cost is three numbers compared in order.

## Key insight

A move only ever adds to a triple. So the smallest waiting triple can't be beaten later, and its cell is final.

## Questions that lead there

1. Show `question`. The top row takes two moves and the green route takes four. Why does the green one win?
2. How would you write a route's cost so that two routes are easy to compare?
3. Show `every-route`, then step through it. At each step, ask which column decides.
4. How many routes would a larger grid have? Is listing them an option?
5. Two routes reach the same cell with different triples. Do you ever need the larger one again?
6. Several cells are waiting. Which one's triple can you already trust, and why?
7. What does a move onto a charging cell add to the triple? And a move onto any other cell?
8. Show `cheapest-first`, then step through it. Before each step, ask which waiting cell goes next.
9. Row 0, column 2 is only two moves away. Why is it still waiting at the end?
10. Can two routes tie on charges and battery but differ in moves?

## Traps

- **Taking the shortest route.** Ask: "Which of the three totals counts most?" A search that puts moves first fails `detour-trap`.
- **Adding the three totals into one sum.** Ask what one charge is worth in battery. The sum treats them alike, so it also fails `detour-trap`.
- **Keeping the lowest of each total separately.** The three numbers must come from one route. On `detour-trap` this mixes two routes into an answer no route has.
- **Using battery on a charging cell.** Ask what a move onto a charging cell costs. `one-charge-row` has one such move and shows the extra unit.
- **Moving only right and down.** The destination can be above or left of the start, as in `reverse-column`.

## Prerequisites

- Walking a grid to its four neighbours.
- A priority queue, which hands back its smallest item.
- Shortest paths with one number as the cost.
