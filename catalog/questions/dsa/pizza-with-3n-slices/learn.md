## Pattern

Dynamic programming along a row, with one total for each number of picks. The circle is cut into two rows first.

## Key insight

The game is only a choice: you can end up with any `n` slices that don't touch, and with nothing else. The first and last slices touch, so leave one of them out and the circle becomes a row. In a row, taking a slice adds it to the best total two slices back, with one pick fewer.

## Questions that lead there

1. Show `question`. You take the 5 first. Which slices do Alice and Bob take, and what is left?
2. How would you find the best total with no cleverness at all? Show `every-game`, then step through it.
3. Before the last step, ask which cells of the grid have a cross. What do those pairs have in common on the pizza?
4. How many games are there with ten rounds?
5. Can two slices that touch ever both be yours? Why not?
6. Can any three slices that don't touch be yours? Show `any-set`, then step through it. Which wanted slice is safe to take first?
7. So what is the question without the rounds?
8. Which two slices touch on the pizza but not in the list? What must every choice leave out?
9. In a plain row, what are the two choices at each slice? If you take it, which earlier total can you add it to?
10. Why does the total also need the number of picks?
11. Show `two-rows`, then step through it. At each step, ask for both sums before the sentence gives them.

## Traps

- **Taking the largest slice each time.** Ask what the friends get when you take the first 6. Let them run `greedy-largest-trap`.
- **Solving the circle as one row.** Ask which two slices touch but look far apart in the list. Let them run `wrap-around-pair`.
- **Always leaving out the first slice.** Ask whether the best choice could need it. Let them run `example-1`.
- **Building on the total one slice back.** Ask which slice that total may already hold. Let them run `rising-twelve`.
- **Not counting the picks.** Ask how many rounds there are. Let them run `all-equal-slices`.

## Prerequisites

- Choosing items from a row when two side by side can't both be taken.
- Filling a table where each cell is worked out from earlier cells.
- Splitting a problem into cases that together cover every answer.
