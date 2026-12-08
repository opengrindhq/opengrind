## Resolve the closest approaching pair, again and again

Keep the robots in order along the line. Two neighbours can only collide when the left one moves right and the right one moves left. Among all such pairs, the one with the smallest gap collides first. Resolve that collision: remove the loser, or remove both on a tie, and reduce the winner's health by one. Then look for the next closest pair, and repeat until no approaching pair is left.

This follows the real timeline, so it is correct. Each collision needs a scan of the line, and there can be up to n collisions, so the work is O(n^2) time. It is fine for a few hundred robots, but far too slow at the limit of 100,000.

## Sort by position and fight with a stack

Sort the robots by position and walk along the line. A right-moving robot can only be hit by a left-moving robot further along. So keep the right-movers still in play on a stack, the nearest one on top.

When a left-mover arrives, it fights the top of the stack. If the right-mover has less health, it dies, and the left-mover drops by one and keeps fighting the next one down. If the right-mover has more, it drops by one and the left-mover dies. On a tie, both die. The left-mover stops once it dies or the stack is empty. A left-mover that survives an empty stack is standing.

Take the second example, with healths `5, 10, 2, 7` at positions `6, 2, 9, 4` moving `R, R, L, L`. Sorted by position, the robots are: the one at 2 moving right, the one at 4 moving left, the one at 6 moving right, and the one at 9 moving left.

- The robot at 4 (health 7) fights the robot at 2 (health 10). The robot at 2 drops to 9, and the one at 4 dies.
- The robot at 9 (health 2) fights the robot at 6 (health 5). The robot at 6 drops to 4, and the one at 9 dies.

The survivors are the robot at 6 with health 4 and the robot at 2 with health 9. In input order, the answer is `[4, 9]`.

Sorting takes O(n log n) time, and each robot is pushed and popped at most once, so the whole job is O(n log n) time and O(n) space.
