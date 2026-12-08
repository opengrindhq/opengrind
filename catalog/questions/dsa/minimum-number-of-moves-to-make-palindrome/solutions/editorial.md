## Match the first letter with its last copy

The first letter must end up mirrored by another copy of itself. Take the last copy of that letter in the string and move it to the far end with adjacent swaps, counting each swap. Then drop both ends and repeat on what is left. If the first letter has no other copy, it is the odd letter. Move it to the centre of what remains, which takes half the remaining length in swaps, and drop it.

Why it works: the last copy sits closest to the far end, so pairing with it spends the fewest swaps on this pair. Any other copy would cost at least as much now, and an exchange argument shows that choosing the last copy never raises the total. Each pair placed stays fixed, so what remains is the same problem on a shorter string.

Time `O(n^2)`, space `O(n)`: each step scans and removes from a list, and there are about n/2 steps, so the work adds up to quadratic.

Walkthrough on example 1, `xxyyx`, expected 1:

| Step | String | First letter | What happens | Swaps | Total |
|---|---|---|---|---|---|
| 1 | xxyyx | x | The last x is already at the far end, so pair them and drop both | 0 | 0 |
| 2 | xyy | x | No other x, so it is the odd letter. Move it to the centre: yxy | 1 | 1 |
| 3 | yy | y | The last y is already at the far end, so pair them and drop both | 0 | 1 |

Nothing is left, and the total is 1.
