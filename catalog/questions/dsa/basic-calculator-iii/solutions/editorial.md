## Two stacks, one pass

An operator can't always be applied when you read it. In `2+3*4`, the 3 looks like the right side of the `+`. The `*` that comes next claims it first.

The simplest way follows the rules by hand. Find an innermost bracket, work it out, write its value back, and search again. That is correct once negative values are handled, but every bracket means another pass over the string. With `n` characters, that can take O(n²) time. We want to read the string once.

### Let an operator wait

Keep two stacks, lists where you add and take only at the top. One holds numbers. The other holds operators that have been read but not applied. Applying an operator takes the two newest numbers and puts the result back.

An operator is applied only when nothing that comes later can claim its right side. So `+` and `-` get rank 1, and `*` and `/` get rank 2. A higher rank binds tighter. A new operator looks at the one on top of the stack:

- **The new one ranks higher:** the one on top must wait. The new one goes on top of it.
- **The same rank or lower:** the one on top is safe to apply. Apply it, then look at the next one on top.

At the end of the string, apply whatever is left, from the top down. The picture below runs `2+3*4`. Watch the `+` stay at the bottom until the `*` is done.

<figure data-figure="waits"></figure>

Without ranks, the same code reads strictly from left to right. On the same string it takes the 3 too soon and returns 20.

<figure data-figure="too-soon"></figure>

### The same rank goes left to right

In the fourth example, `9/2*3`, both operators have rank 2. The `/` came first, so it must be applied before the `*` goes on. That is why the test is "the same rank or lower", not only "lower".

<figure data-figure="same-rank"></figure>

If the `/` waited here, the `*` would go first. That gives `9/6`, which is 1. The answer is 12.

### A bracket is a wall

A `(` goes on the operator stack as a marker. Operators inside the bracket stop when they reach it, so they never touch what waits outside. A `)` applies everything above the `(`, then takes the `(` off. The bracket is now one number.

<figure data-figure="bracket"></figure>

The last step shows a second trap. Division must round toward zero, so `-3/2` is -1. Python's `//` rounds down and gives -2. The Python code divides the sizes and then puts the sign back.

Brackets can sit inside brackets. The one opened last ends first, and its `(` is always the newest one on the stack. The picture below runs the third example.

<figure data-figure="nested"></figure>

### Why it is correct

An operator is applied in three cases: an operator that binds no tighter arrives, its bracket ends, or the string ends. In each case, nothing later can claim its right side. Everything it depends on lies above it and has already been applied. So its two sides are the two numbers on top.

### Cost

Each character is read once. Each operator goes on the stack once and comes off once, so this is O(n) time. A string that is mostly open brackets keeps them all waiting, so the stacks take O(n) space.
