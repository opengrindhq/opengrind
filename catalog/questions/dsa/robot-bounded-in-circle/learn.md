## Pattern

Simulate one round of a repeating process, then reason about what every later round must do.

## Key insight

A pass depends only on the way the robot faces when it begins. If one pass leaves it facing north, every pass makes the same move, so it stays near only if that move is nothing. If it faces another way, the moves turn with it and cancel within four passes.

## Questions that lead there

1. Show `question`. Where is the robot after one pass, and which way does it face?
2. How could two numbers hold the way it faces? What does a left turn do to them?
3. With no cleverness at all, how would you look for a robot that stays near?
4. Show `whole-passes` and take its first step. The robot faces west now. What will the same letters do on the next pass?
5. Step through the rest. Which passes cancel each other?
6. What is the only thing that can make one pass differ from another?
7. If a pass ends facing north, how does the next pass compare with it? Show `same-way`, then step through it.
8. If a pass ends facing south, what does the next pass do? Show `turned-round`, then step through it.
9. So which two things must you check after one pass, and is one of them enough?

## Traps

- **Checking only the position.** Ask: "The robot is off the origin but faces west. Where does the next pass take it?" Let them run `left-then-walk`.
- **Treating any turn as a loop.** Ask: "If two turns undo each other, which way does the next pass set off?" Let them run `turns-cancel`.
- **Checking only the facing.** Ask: "What if the robot faces north, but on the origin?" Let them run `square`.
- **Losing half of a turn.** The new dy needs the old dx. Ask: "The robot faces west, (-1, 0), and turns left. Which two numbers come out, and in which order did you work them out?"

## Prerequisites

- Going through a string while keeping a position and a direction.
- Coordinates on a grid, with y growing upward.
