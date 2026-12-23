## Recount before each character

Every `(` looks the same, and so does every `)`. We must tell the ones on the edge of a block from the ones inside it.

A block ends when every pair has closed. So a bracket is on the edge of a block when no other pair is open around it. For each kind of bracket, that means:

- A `(` starts a block when no pair is open before it.
- A `)` ends a block when no pair is open after it.

The simplest way to know is to count. For each bracket, go back to the start of the string. Every `(` before it adds one and every `)` takes one away.

The picture below decides the first example this way, one bracket per row. A green box is kept and a crossed one is dropped.

<figure data-figure="recount"></figure>

The answer is right, but look at the shaded triangle. The last bracket rereads the nine before it, and the row above had just read eight of them. For 100,000 brackets that is about 5 billion reads. It is O(n²) time, and O(n) space for the output.

## Keep a running depth

One more bracket changes the count by exactly one. So don't start again: carry the count along. Call it `depth`, the number of pairs open right now.

The order of the two steps matters, because a bracket's own pair must not count as being around it:

- At `(`, check first, then add one. Its own pair isn't open yet.
- At `)`, take one away first, then check. Its own pair has just closed.

Either way, keep the bracket when the depth you check is above zero.

The picture below runs this on the same string. Each blue bar covers what sits inside one open pair. Watch the brackets with no bar over them.

<figure data-figure="depth"></figure>

Four brackets have no bar, two for each block. They are the ones the question asks us to remove.

### Why it's correct

At every check, `depth` is the number of pairs open around that bracket. Zero means nothing is around it, so it is the first or last bracket of its block. Above zero means it sits inside a block, so it stays.

### Three ways to get it wrong

**Cutting the ends off the whole string.** On `()(()())` that returns `)(()()`, which isn't even balanced. The answer is `()()`. The two ends belong to different blocks.

**Stopping after the first block.** On `(())()` that returns `()()`, but the answer is `()`. The count comes back to zero once for each block.

**Checking a `)` before taking one away.** Its own pair then counts as open, so every `)` is kept. On `()` that returns `)`, but the answer is the empty string.

### Cost

Each bracket is read once and takes constant work, so this is O(n) time. The output can hold almost the whole string, so it is O(n) space. Beyond the output, we store only one number. A stack would work too, but with one kind of bracket only its size would matter.
