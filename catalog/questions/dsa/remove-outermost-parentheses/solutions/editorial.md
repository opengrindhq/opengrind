## Recount before each character

Each character is either on the edge of a block or inside one. A `(` is on the edge when no bracket is open before it. A `)` is on the edge when it closes the last open bracket.

So for every character, count the opening and closing brackets before it. Keep the character if it is inside a block, and drop it otherwise. The check is correct, but the recount repeats work for every character: O(n²) time, O(n) space for the output.

## Keep a running depth

Recounting from the start is wasteful. Carry the count forward instead. Keep one number, `depth`, for how many brackets are open right now.

- An opening bracket is inside a block when `depth` is above zero before it. Keep it, then add one to `depth`.
- A closing bracket is inside a block when `depth` is still above zero after it. Subtract one from `depth`, then keep it if `depth` is above zero.

Each character is looked at once: O(n) time, O(n) space for the output.

Take `((()()))()`. The depth before each character is 0, 1, 2, 3, 2, 3, 2, 1, 0, 1. The first `(` starts at depth 0, so it is dropped. The final `)` closes back to 0, so it is dropped. The characters in between are kept, giving `(()())`. The lone `()` at the end leaves nothing.
