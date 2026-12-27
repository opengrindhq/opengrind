## Walk every move once

Typing all `k^n` codes one after another opens the lock, but it wastes digits. Codes can overlap. The hard part is to overlap them all without getting stuck.

### How short can it be?

The first code takes `n` digits. After that, each new digit completes one more group of `n`. So a string that never repeats a code has `k^n + n - 1` digits, and no string can be shorter. We need to find one that short.

### A code is a move

Look at what the next digit can open. It depends only on the last `n - 1` digits typed. Call those digits a block.

Say the last two digits are 01, on a lock with three-digit codes. Typing 1 opens the code 011, and now the last two digits are 11. So each code is a move from one block to another. In the picture below, a block is a box and a code is an arrow.

<figure data-figure="moves"></figure>

Now the task has a new shape: follow every arrow exactly once. Such a walk opens every code, and it never wastes a digit.

### The walk that never backs up

Try the simplest walk. From each block, type the smallest digit that opens a new code. Stop when there is none.

The picture below runs it on a small lock, with `n = 2` and `k = 2`. A block is now a single digit, and there are four codes. Watch which arrow is left at the end.

<figure data-figure="stranded"></figure>

### Where a walk can get stuck

Every block has `k` arrows out, one for each digit typed next. It also has `k` arrows in, one for each digit that could have come first. So each time a walk enters a block, there is an arrow left to leave by. The one exception is the block where the walk began, because it was left once before it was ever entered.

So a walk can only get stuck where it started. No arrow is left there, so the digit that led there can safely be the last of the string. We write the string from its end.

Keep the walk in a stack, a list where you add and remove at the same end. Then repeat one step:

- If the block on top has an unused arrow, type its digit and push the block it leads to.
- If it has none, pop it, and write its digit in front of what is finished.

After a pop, the block below is on top again. If an arrow is left there, a detour starts. In the picture below, watch the gap between the two rows. The detour fills it exactly.

<figure data-figure="from-the-end"></figure>

This way of using every edge of a graph once is Hierholzer's algorithm. The walk is an Eulerian circuit, and the string is known as a de Bruijn sequence.

### Why it is correct

A detour starts at a block whose arrows in and out are still balanced. So it can only get stuck back at that block, and it fits into the string right there.

No arrow is missed either. A block is popped only when all its arrows are used, so every block they lead to was visited too. Typing a block's digits reaches it from anywhere, so every block is visited.

### In the code

A block is stored as a number, written in base `k`. Typing `d` gives `(v * k + d) % nodes`: add the digit at the end, then drop the first one. There are `k^(n - 1)` blocks. For `n = 1` that is one empty block, and every arrow leads back to it.

Three slips break the answer:

- Counting `k^n` blocks. Then the last `n` digits decide the move, and on `example-3` the string has 18 digits instead of 10.
- Leaving out the `n - 1` zeros of the first block. On `example-2` the string is one digit short.
- Not reversing the digits, which were written down last to first. On `example-3` the length is right, but some codes are missing.

### Cost

Each code is pushed once and popped once, so the time is O(k^n). The stack and the string hold up to one entry for each code, which is O(k^n) space. A recursive walk would go 4096 calls deep on the largest lock, past Python's default limit, so the code keeps its own stack.
