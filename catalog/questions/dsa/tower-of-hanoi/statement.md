Three rods stand side by side, numbered 1, 2 and 3. Rod 1 holds `n` disks. They are stacked with the largest at the bottom and the smallest at the top. Disk sizes are the numbers 1 to `n`, where 1 is the smallest.

Move every disk off rod 1 so that all `n` disks end up together on one rod, either rod 2 or rod 3. Follow these rules:

- You may move only the top disk of a rod, onto another rod.
- You may move one disk per move.
- A disk may never sit on a smaller disk.

Return the list of moves in order. Each move is a pair `[from, to]`: the rod the disk leaves and the rod it lands on. Any legal sequence that ends with all disks on rod 2 or rod 3 is accepted. The sequence must have fewer than `2^n` moves.

## Constraints

- `1 <= n <= 11`
