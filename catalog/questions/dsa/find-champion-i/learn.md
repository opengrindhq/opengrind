## Pattern

Elimination: compare two teams, drop the weaker one, and carry the stronger one on through a single pass.

## Key insight

The weaker team of any pair can't be the champion. So one cell rules out one team, and after `n - 1` cells only the champion is left.

## Questions that lead there

1. Show `question`. What does a 1 in row 2, column 0 say about those two teams?
2. Where in the grid would you look to see every team that is stronger than team 0?
3. How would you find the champion with no cleverness at all? Show `check-each`, then step through it.
4. Look at a red cell. Which team does it put out, and what else does it tell you?
5. Take any two teams and read their one result. Can the weaker one still be the champion?
6. What if the cell is 0 instead? Who is out then?
7. So how many teams does one cell rule out? How many cells until one team is left?
8. Which team should you carry on with after each result? Show `one-out`, then step through it.
9. The team left at the end was never compared with everyone. Why are we sure nobody is stronger?

## Traps

- **Swapping the two indices.** Ask: "Which team does a 1 in this cell call stronger?" Reading the candidate's row at the next team's column walks to the weakest team. Let them run `chain-of-four`.
- **Comparing with the previous team.** Ask: "Who should the next team be measured against?" Beating the team just before it is not enough. Let them run `random-small-1`.
- **Stopping one team early.** Ask whether the last team has been compared with anyone. Let them run `last-team-wins`.
- **Taking the first team that wins anything.** Ask whether one win makes a champion. Let them run `last-team-wins`.

## Prerequisites

- Reading a square matrix by row and by column.
- A single pass that carries one value along.
