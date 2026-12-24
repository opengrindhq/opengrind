## Simulate many passes

The robot never stops, so we can't watch its whole path. We need some moment when we can be sure of the rest.

Coming back to the origin is such a moment. Call one run through the string a pass. If a pass ends on the origin, the robot will never get away. We'll see why below. So run pass after pass, and check the position after each one.

A place is two numbers, `x` and `y`. The way it faces is two more, `dx` and `dy`, which each step adds to the place. North is `(0, 1)`. A left turn makes `(dx, dy)` into `(-dy, dx)`, and a right turn makes it into `(dy, -dx)`.

The picture below runs `GLG`, a whole pass at each step. Compare each pass with the one before it.

<figure data-figure="whole-passes"></figure>

Each pass is the same walk, turned a quarter to the left. The third pass cancels the first, and the fourth cancels the second. The robot is home after four passes.

But when do we give up on a robot that hasn't come back? The code stops after 1,000 passes and returns false. That is safe, because a robot that stays near is home within four. It is also wasteful: up to 1,000 passes over `n` letters is O(1000 n) time. The space is O(1).

## Check one pass

The letters never change. So a pass depends on one thing only: the way the robot faces when the pass begins. That means one pass is enough to know all the others.

Suppose the first pass ends facing north again. Then the second pass makes exactly the same move, and so does every pass after it. The picture below runs the third example, `LGRG`. Watch the two checks after the last letter.

<figure data-figure="same-way"></figure>

The move of one pass was one left and one up. Repeating it never cancels, so the answer is false. Only a move of nothing, back on the origin, keeps such a robot near.

Now suppose the pass ends facing any other way. The next picture runs the first example, `RRGGG`.

<figure data-figure="turned-round"></figure>

The robot ends off the origin, yet the answer is true, because the next pass is turned as well.

### Why turning is enough

- **Facing south.** The next pass makes the opposite move. Two passes cancel.
- **Facing west or east.** Each pass is a quarter turn from the last, as in `GLG` above. Passes one and three are opposite, and so are two and four. Four passes cancel.

Either way the robot is back on the origin, facing north. From there it repeats the same closed loop. So it stays near when it ends on the origin **or** faces a new way. It escapes only when both checks fail.

### Two checks that aren't enough

Checking only the position fails on `GLG`, the test `left-then-walk`. The first pass ends off the origin, but the robot faces west and will come home.

Looking for any `L` or `R` fails on `GLRG`, the test `turns-cancel`. The two turns undo each other. What counts is the way the robot faces at the end of the pass.

### Cost

One pass reads each letter once, so it takes O(n) time. The code keeps four numbers and two answers, so it takes O(1) space.
