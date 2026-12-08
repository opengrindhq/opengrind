## Scan the pieces from the left

The command is a row of pieces, and each piece starts with a character that tells you its length. A `G` is one character. An opening bracket starts either an empty pair `()` of two characters, or the four-character `(al)`. So walk the command from the front. For a `G`, append `G` and move one step. For an opening bracket, look at the character after it: a `)` means an empty pair, which becomes `o`, and anything else means `(al)`, which becomes `al`. Move past the whole piece each time.

On the first example, `command = "G(al)()G"`:

| Start at | Piece | Decoded | Next position |
|---|---|---|---|
| 0 | G | G | 1 |
| 1 | (al) | al | 5 |
| 5 | () | o | 7 |
| 7 | G | G | 8 |

The result is `GaloG`.

Each character is read once and each piece is appended once, so the time is O(n) and the output takes O(n) space.

Two shortcuts are wrong. Stripping every bracket loses the letter an empty pair should give. Replacing only the empty pairs leaves the al pieces with their brackets. Both fail on the trap tests. A pair of replace calls can also be made to work, since the two patterns never overlap, but the scan is the one to build from.
