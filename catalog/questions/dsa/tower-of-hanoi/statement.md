Three rods stand side by side, numbered 1, 2 and 3. Rod 1 holds `n` disks, stacked with the largest at the bottom and the smallest at the top. Each disk is named by its size, from 1, the smallest, to `n`. Rods 2 and 3 are empty.

<figure data-figure="question"></figure>

Move all `n` disks so that they end up together on rod 2 or on rod 3. Follow these rules:

- Move one disk at a time: the top disk of one rod, onto another rod.
- Never put a disk on top of a smaller one.

Return the list of moves in order. Each move is a pair `[from, to]`: the rod the disk leaves and the rod it lands on. The list must have fewer than `2^n` moves. Any list that follows the rules is accepted.

## Constraints

- `1 <= n <= 11`
