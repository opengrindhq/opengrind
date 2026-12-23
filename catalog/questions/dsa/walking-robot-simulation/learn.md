## Pattern

Simulation with a hash set: follow the rules one small step at a time, and make the check that runs at every step cheap.

## Key insight

The walk is short, at most 9 cells for each command, so taking it cell by cell is fine. Only the question "is the next cell a wall?" is slow, and a hash set answers it with one lookup.

## Questions that lead there

1. Show `question`. What are the first three things the robot does?
2. The third command asks for four cells. Where does the robot stop, and what happens to the rest of that move?
3. How could two numbers hold the way the robot faces? What does a right turn do to them?
4. Show `by-command`, then step through it. Which cell gives the answer, and is it the last one?
5. Before each step, how would you find out whether the next cell is a wall, with no cleverness at all?
6. Show `scan-cost`, then step through it. How many comparisons is that for 90,000 cells and 10,000 walls?
7. Which part is too slow: the walk, or the check?
8. What could you build from the walls, once, so that each check is one lookup? Show `one-lookup`, then step through it.
9. Could the robot jump to the end of a move and check only that cell? Let them answer, then show `jump-over`.

## Traps

- **Jumping the whole move.** Ask: "What if a wall stands between the start and the end of the move?" Let them run `wall-up-the-lane`.
- **Stepping onto the wall.** Ask: "Can the robot ever stand on a wall?" Let them run `wall-next-cell`.
- **Swapping the two turns.** Ask: "The robot faces north and gets -1. Which way does it face now?" Let them run `turn-matters`.
- **The wall on the origin.** Ask: "Does a wall under the robot stop its first step?" Let them run `wall-behind`, then `origin-wall-reentry` for the way back.

## Prerequisites

- Going through a list of commands while keeping a position and a heading.
- Pairs of integers as coordinates, and asking whether a pair is in a set.
