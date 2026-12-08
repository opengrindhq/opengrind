A robot stands at the origin of an infinite grid, facing north, which is the positive y direction. It carries out a string of instructions one letter at a time. When the string runs out, it starts the same string again, and keeps doing so forever.

Each letter is one command:

- `G`: move one unit in the direction the robot is facing.
- `L`: turn 90 degrees to the left.
- `R`: turn 90 degrees to the right.

Return `true` if some circle on the plane contains the robot's whole path, however long it keeps repeating the string. Return `false` otherwise.

## Constraints

- `1 <= instructions.length <= 100`
- Each character of `instructions` is `G`, `L` or `R`.
