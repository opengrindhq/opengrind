## Recurse from the definition

The definition is already a recursion: the value at `n` is the sum of the values at `n - 1` and `n - 2`, and positions 0 and 1 stop it. The code writes that down directly.

It is correct, and with `n` at most 30 it finishes quickly enough to be a fair first attempt. Every call makes two more calls, and the same small positions are worked out again and again. Asking for position 30 makes well over a million calls. The cost roughly doubles with each step up in `n`: O(2^n) time, and O(n) space for the call stack. The limit keeps it workable here, but the growth is the lesson.

## Keep the last two values

Each value depends only on the two before it. So keep just those two. Start with the pair (0, 1). Each step turns the pair (a, b) into (b, a + b). After `n` steps the first value of the pair is the answer.

Take `n = 9`:

| Step | Pair (a, b) |
|---|---|
| 0 | (0, 1) |
| 1 | (1, 1) |
| 2 | (1, 2) |
| 3 | (2, 3) |
| 4 | (3, 5) |
| 5 | (5, 8) |
| 6 | (8, 13) |
| 7 | (13, 21) |
| 8 | (21, 34) |
| 9 | (34, 55) |

The first value after nine steps is 34, which is the value at position nine.

The loop runs `n` times with constant work each time: O(n) time and O(1) space. For `n` up to 30 the answer is at most 832040, so it fits in an ordinary integer.
