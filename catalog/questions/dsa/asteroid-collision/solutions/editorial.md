## Keep the survivors in a stack

Go through the asteroids from left to right and keep the survivors so far in a stack, newest on top. A right-moving asteroid meets nothing that is already behind it, so it just goes on the stack. The trouble is a left-moving asteroid, because it can meet the right-movers on the stack.

When a left-moving asteroid arrives, it meets the top of the stack first, since that is the nearest right-mover. Compare sizes. If the right-mover is smaller, pop it and keep going, because the left-mover may meet the next one down. If they are the same size, pop it and destroy the left-mover too, so stop. If the right-mover is bigger, the left-mover is destroyed and stops there. If the stack runs out of right-movers, the left-mover survives and goes on the stack. A left-mover never meets a survivor that also moves left, so the loop stops at a top that is not moving right.

Each asteroid is pushed once and popped at most once, so the whole pass is O(n) time and O(n) space.

On the first example, `[3, -1, -4, 2]`:

| Incoming | Stack before | What happens | Stack after |
|---|---|---|---|
| 3 | empty | pushed | [3] |
| -1 | [3] | 3 is bigger, -1 destroyed | [3] |
| -4 | [3] | 3 is smaller, popped; stack empty, -4 survives | [-4] |
| 2 | [-4] | moves right, pushed | [-4, 2] |

The answer is `[-4, 2]`.
