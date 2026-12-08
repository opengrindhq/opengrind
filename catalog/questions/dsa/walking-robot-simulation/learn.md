## Pattern

Simulation: follow the instructions exactly, one small step at a time, and keep the one number you care about.

## Key insight

The walk is short, so following it cell by cell is cheap. The cost sits in the wall check, which must be quick. A blocked move is also easy to get wrong: the robot stops on the cell before the wall and drops only the rest of that command. The next command starts from where it stopped.

## Questions that lead there

1. How far can the robot walk in total? Is that too many cells to step through?
2. What is the robot's next cell during a move? How would you know whether it holds a wall?
3. What does a blocked move do to the rest of that command, and to the commands after it?
4. How can you keep track of the way the robot faces, without a long chain of ifs?
5. If you checked every wall on each step, how many checks would that be in the worst case?
6. Which kind of lookup takes about the same time, however many walls there are?

## Traps

- **Stepping onto the wall.** Ask: "Can the robot ever stand on a wall?" Let them run `wall-next-cell`.
- **Jumping the whole move.** Ask: "What happens to a wall that sits between the start and the end of a move?" Let them run `wall-up-the-lane`.
- **Turning the wrong way.** Ask: "After a right turn, which way is the robot facing?" Let them run `turn-matters`.
- **The walled origin.** Ask: "Does a wall on the start cell stop the first step?" Let them run `wall-behind`, and then `origin-wall-reentry` for the return trip.

## Prerequisites

- Reading a list of commands in order and keeping state between them.
- Pairs of integers as coordinates, and how a set or dictionary checks membership.
- The squared distance, `x * x + y * y`, and why it avoids square roots.
