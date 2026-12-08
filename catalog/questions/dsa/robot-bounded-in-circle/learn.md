## Pattern

Simulate a repeated sequence of moves and ask whether the path runs off forever or comes back.

## Key insight

Tracking the position and the facing for one pass is enough. If the robot ends at the start, or turns, the later passes repeat in a closed loop. If it ends facing north away from the start, it repeats a straight move and escapes.

## Questions that lead there

1. Follow the robot through one pass. Where does it end?
2. What does it do on the second pass if it ended facing west?
3. If it ended facing north, what does the next pass look like compared with the first?
4. Can a straight line ever stay inside a circle?
5. Which two things must you check after one pass?

## Traps

- **Checking only the position.** Ask: "What is the robot facing when the pass ends, and does the next pass care?" Let them run `left-then-walk`.
- **Treating any turn as a loop.** Ask: "If two turns cancel, does the robot still face north at the end?" Let them run `turns-cancel`.

## Prerequisites

- Coordinates and direction vectors on a grid.
- Simulating a sequence of commands.
- Reasoning about repeated patterns.
