## Hold operators until they can leave

The operands are easy: they keep their order. The hard part is where each operator goes. In `a+b*c-d`, you read the `+` early, but you can't write it yet. The `*` that comes later has the first claim on `b`.

By hand, you could find the operator that is done last and split the expression there. Rewrite each side the same way, then put that operator at the end. That is correct, but every split scans the characters again. With `n` characters, that can take O(n²) time. We want to read the expression once.

### Let an operator wait

An operator can be written once its right side is finished. The next operator tells you whether it is. So write operands at once, and let each operator wait until then.

Waiting operators go on a stack, a list where you add and take only at the top. Give each operator a rank: 1 for `+` and `-`, 2 for `*` and `/`, 3 for `^`. A higher rank binds tighter. A new operator looks at the one on top:

- **The new one ranks higher:** the one on top keeps waiting. The new one goes on top of it.
- **The same rank or lower:** the one on top is finished. Write it, then look at the next one.

The new operator then goes on the stack itself. When the expression ends, write whatever still waits, from the top down. The picture below runs `a+b*c-d`. Watch the `+` stay at the bottom until the `*` has left.

<figure data-figure="waits"></figure>

Without the ranks, the `+` leaves as soon as the `*` arrives. The result, `ab+c*d-`, adds `a` and `b` first. The answer is `abc*+d-`.

<figure data-figure="too-soon"></figure>

### A bracket is a wall

A `(` goes on the stack as a marker. An operator inside the bracket stops looking when it reaches the marker, so it never touches what waits outside. A `)` writes every operator above the newest `(`, then throws that `(` away.

The picture below runs `a*(b-c)+d`. The `*` binds tighter than the `-`, yet it must wait for the whole bracket.

<figure data-figure="wall"></figure>

### Powers group the other way

`2^3^2` means `2^(3^2)`, so the second `^` must be written first. A new `^` therefore leaves an equal `^` waiting. This is the one exception to "the same rank or lower". The picture below runs the third example.

<figure data-figure="power"></figure>

If the first `^` left when the second arrived, the result would be `23^2^`. That means `(2^3)^2`, which is 64. The right value is 512.

This way of converting an expression is known as the shunting-yard algorithm.

### Why it is correct

An operator is written in three cases: a later operator can't claim its right side, its bracket closes, or the expression ends. In each case its right side is finished. Anything waiting above it belongs to that right side, and has already been written. So each operator lands straight after its two operands.

### Cost

Each character is read once. Each operator goes on the stack once and comes off once, so this is O(n) time. The stack and the answer hold at most `n` characters, so it is O(n) space.
