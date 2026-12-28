## Pattern

Dynamic programming over a grid, where each cell keeps one count for each remainder.

## Key insight

Two routes that reach a cell with the same remainder get the same numbers added from there on, so they both count at the end or neither does. A cell only needs to know how many routes leave each remainder.

## Questions that lead there

1. Show `question`. What decides whether a route counts, and when do you know it?
2. How would you count them with no cleverness at all? Show `every-route`, then step through it.
3. This grid has 6 routes. Guess how many a 20 by 20 grid has.
4. Look at the "leaves" column. How many different sums are there, and how many different remainders?
5. Two routes reach the middle cell, with sums 8 and 11. Show `same-remainder` up to where they meet. What do both leave when divided by 3?
6. Both now carry on the same way. Can one of them count and the other not? Show the rest of the table.
7. So what is the least a cell must remember about the routes that reach it?
8. A cell's value is 7 and `k` is 3. To leave 0 after it, what must a route have left before it?
9. From which cells can a route arrive? Show `fill`, then step through it, and ask for the green column before each step.
10. Which count in the last cell is the answer? Which rows of counts could we have thrown away by then?

## Traps

- **Starting the first cell at remainder 0.** Ask: "Is the first cell part of the sum?" Let them run `start-cell-counts`.
- **Moving the remainder the wrong way.** Ask: "You want to leave 0 after adding this value. What did the route leave before?" Let them run `example-4`.
- **Keeping only yes or no for each remainder.** Ask: "How many routes leave 2 at the middle cell?" Let them run `example-4`.
- **Keeping only the routes that divide evenly so far.** Ask: "Can a route that leaves 2 now still count at the end?" Let them run `example-1`.
- **Leaving out the modulo.** Ask how many routes a big grid of zeros has. Let them run `twenty-zeros`.

## Prerequisites

- Remainders, and what adding a number does to one.
- Counting the routes through a plain grid, from above and from the left.
- Taking a large count modulo `10^9 + 7` as you go.
