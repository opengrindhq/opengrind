## Try every cut

A cut splits `s` into a left part and a right part, and both must be non-empty. For each of the `n - 1` cuts, count the zeros on the left, count the ones on the right, and add them. Keep the largest total.

Counting each part from scratch costs O(n) per cut, so this is O(n²) time and O(1) space. The limit is 500 characters, so this is fast enough. It is a sound answer for this problem size.

## Sweep the cut across once

Moving the cut one character to the right changes the score by exactly one step. The character that moves over was either on the right side (a `1` gave a point there, so it now loses it) or it is a `0` (which now gives a point on the left).

So start with the cut before the first character. Then the right side holds every `1` in `s`, and the left side holds no zeros. Walk the cut right one character at a time, updating two counts. Keep the largest total of the cuts that leave both parts non-empty, so the starting position is not counted and the last character never moves over.

This is O(n) time and O(1) space.

Take `10010`. The total number of ones is 2, so the score starts at 0 + 2. Moving past each character gives:

| Character passed | Zeros on left | Ones on right | Score |
|---|---|---|---|
| `1` | 0 | 1 | 1 |
| `0` | 1 | 1 | 2 |
| `0` | 2 | 1 | 3 |
| `1` | 2 | 0 | 2 |

The best score is 3, after the third character.
