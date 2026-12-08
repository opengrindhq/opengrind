## Track both axes with two totals

Only the final position matters, and the order of the moves does not change it. So the walk can be reduced to two totals. The vertical total goes up by one for `U` and down by one for `D`. The horizontal total goes up by one for `R` and down by one for `L`. Read the moves once, changing one total at each letter.

At the end, the robot is at the origin exactly when both totals are zero. Up cancels down, and right cancels left, so a walk with equal counts of each opposite pair comes back to start, and a walk with any unequal pair does not.

The loop reads each of the up to 20,000 letters once, so the time is O(n). Only two totals are kept, so the space is O(1).

Walk through `moves = "URDL"`:

| Move | Vertical total | Horizontal total |
|---|---|---|
| start | 0 | 0 |
| `U` | 1 | 0 |
| `R` | 1 | 1 |
| `D` | 0 | 1 |
| `L` | 0 | 0 |

Both totals are zero at the end, so the answer is true.
