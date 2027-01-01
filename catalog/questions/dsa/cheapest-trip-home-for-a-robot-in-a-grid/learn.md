## Pattern

Count what every route is forced to pay, then find a route that pays only that. Here it turns a search over a grid into one pass over two lists.

## Key insight

A price belongs to a whole row or column. Every route must enter each line after the start, up to and including home. A straight route enters each of them once and nothing else.

## Questions that lead there

1. Show `question`. If the robot moves down one cell, what does it pay? What if it moves right?
2. How would you find the cheapest route if you knew nothing special about the prices? Show `cheapest-cell`, then step through it.
3. Why is a cell's cost final once it is the cheapest one waiting?
4. How many cells would that be for 100,000 rows and 100,000 columns?
5. Does the price of entering a row depend on which column the robot is in?
6. Show `three-routes` up to the first route. Which prices does it pay?
7. Now go left first. Before I show it, which prices will this route pay?
8. Can any route get home without entering one of those rows or columns? Show the detour. What does it add?
9. So what is left to work out? Show `walk-home`, then step through it.
10. Why are two prices crossed out before the robot moves?

## Traps

- **Paying for the start lines.** Ask: "Which move entered the row you started in?" Let them run `start-row-trap`.
- **Leaving out the home line.** Ask: "Which row does the last move up or down enter?" Let them run `rising-rows`.
- **Only handling home below and to the right.** Ask what their loop does when home is above the start. Let them run `tall-thin`.
- **Swapping the two lists.** An up or down move pays a row price. Let them run `example-1`.

## Prerequisites

- Rows, columns and positions in a grid.
- Adding up part of a list, in either direction.
- For the first approach only: a heap, which hands back the smallest item.
