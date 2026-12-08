## Simulate many passes

Run the whole string again and again, up to a thousand times. After each pass, check whether the robot is back at the origin. If it is, the path repeats, so the answer is true. If it never returns, the answer is false.

This is correct. A bounded robot always returns to the origin within four passes. Either the first pass already ends at the origin, or it ends facing another way, and then every pass turns the robot by the same amount, so four passes bring it back to its starting place and facing. Checking up to a thousand passes costs O(1000 n) time, which is wasteful but fast enough at 100 commands. O(1) space.

## Check one pass

Run the string once, tracking the position and the facing. Then look at the end:

- If the robot is at the origin, the path closes after one pass, so it is bounded.
- If it faces a direction other than north, each later pass is the first one turned by the same angle again. Within four passes the turns add up to a full circle and the moves cancel, so the path closes and it is bounded.
- If it faces north and is away from the origin, every pass repeats the same straight move, so it escapes.

That is O(n) time and O(1) space.

Take the first example, `RRGGG`. After one pass the robot is at (0, -3) and faces south. Facing south is not north, so the answer is true. The second pass starts facing south, turns to face north, and walks back to the origin.
