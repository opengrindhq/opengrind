## Pattern

Prefix sums on two rows. One player's choice decides what is left for the other, so weigh what is left at each choice.

## Key insight

If the first robot turns down at column `j`, only two pieces are left: the top row right of `j`, and the bottom row left of `j`. The second robot can reach only one of them, and takes the larger. Moving `j` one column changes each total by one cell, so one pass finds the turn that makes the larger smallest.

## Questions that lead there

1. Show `question`. How many times can a robot go down on a grid with two rows? So what fixes its whole route?
2. How would you find the answer with no cleverness at all? Show `every-pair`, then step through it.
3. In one row of that grid of pairs, which total does the second robot pick? Which row does the first robot then pick?
4. The second robot's turn moves one column right. Which cells change on its route? Show `one-sweep`, then step through it.
5. How many pairs is that for 50,000 columns?
6. Show `two-pieces` up to the first route. Which cells still hold points?
7. Can the second robot reach both pieces on one route? Now show the two pieces.
8. The first robot's turn moves one column right. What happens to each piece?
9. Show `two-totals`, then step through it. Why is the best turn neither the first nor the last here?

## Traps

- **Taking the most points for the first robot.** Ask what that route leaves behind. Let them run `greedy-trap`.
- **Counting the bottom cell under the turn.** Ask who already took that cell. Let them run `middle-best`.
- **Adding the two pieces together.** Ask whether one route can reach both. Let them run `example-4`.
- **Keeping the totals in 32 bits.** Ask how large one row can add up to. In C++ or Java, let them run `all-max`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a sum up to date as one item joins or leaves.
- The smallest of several largest values.
