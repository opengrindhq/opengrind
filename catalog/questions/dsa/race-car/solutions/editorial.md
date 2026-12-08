## Search every position and speed

Treat each pair of (position, speed) as one state. The start is (0, 1). From any state, an `A` leads to (position + speed, 2 × speed), and an `R` leads to (position, -1 or 1). A breadth-first search explores states in order of program length, so the first time it reaches the target, that program is the shortest. This is correct, but speeds double, so the states multiply quickly. Bounding the positions and speeds keeps the search finite. The speeds are powers of two, so there are only a few dozen of them per position, and time and space are O(T log T).

## Best program for every distance

Accelerating `k` times lands on `2^k - 1` with speed `2^k`. Any distance `i` lies between two such landing spots, so it can be reached in one of two ways.

The first way is to overshoot to `2^k - 1`, reverse, and drive back `d = 2^k - 1 - i`. That costs `k + 1` instructions plus the cheapest program for `d`. The second way is to stop early at `2^(k-1) - 1`, reverse, back up `j` steps (which takes `j` accelerations), reverse again, and cover the rest, `i - (2^(k-1) - 2^j)`, with the cheapest program for that distance. Its cost is `k + j + 1` plus that program.

Compute the answers in order from 1 to the target. Each one needs only smaller distances, which are already known. Time is O(T log T) because each distance tries about log T reverse points, and space is O(T).

Walkthrough on `target = 10`. The bit length of 10 is 4, so `2^4 - 1 = 15` is the nearest landing spot above it. Overshooting costs 4 + 1 + the answer for 5, which is 12. Stopping early at `2^3 - 1 = 7` with no backing up costs 4 + 0 + 1 + the answer for 3, which is 2, so 7 instructions. Backing up one step costs 4 + 1 + 1 + the answer for 4, which is 11. The cheapest is 7, from `AAARRAA`.
