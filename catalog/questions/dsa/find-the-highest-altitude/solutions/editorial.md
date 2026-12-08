## Keep a running total

The altitude at any point is the altitude before it plus the gain of the step just taken. So the walk can be followed one step at a time, and one number is enough to carry the altitude forward.

Keep two numbers: the current altitude and the highest altitude seen so far. Start both at 0, because the starting point is a point on the trail too. For each gain, add it to the current altitude, then keep the larger of the highest value and the new altitude.

Walk through `gain = [2, -1, 3, -4]`:

| Step | Gain | Altitude | Highest |
|---|---|---|---|
| start | | 0 | 0 |
| 1 | 2 | 2 | 2 |
| 2 | -1 | 1 | 2 |
| 3 | 3 | 4 | 4 |
| 4 | -4 | 0 | 4 |

The answer is 4.

The loop reads each gain once, so the time is O(n) for n gains. Only two numbers are kept, so the space is O(1).
