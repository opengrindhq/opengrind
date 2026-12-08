## Insert one space at a time

Take the positions in order. Insert a space at each one, shifted right by the number of spaces already added, since every insertion moves the later characters one place. This is correct, but inserting into a string means copying it. With n characters and k spaces, the copies add up to about n · k, which is hopeless when both are near 3 × 10⁵. The extra space used is O(n).

## Walk the string and the positions together

The positions are sorted, and each one refers to the original string. So walk the original string once, from left to right, with a single pointer into the positions list.

At each index `i`, first check whether the pointer's position equals `i`. If it does, add a space and move the pointer on. Then add the character at `i`. Every character is visited once, and each position is used once, so the work is O(n + k) time. The output list holds up to n + k items, so the space is O(n + k).

Walkthrough on `s = "pizza"` with `spaces = [1, 2, 4]`.

| Index | Character | Next position | Space added? | Output so far |
|---|---|---|---|---|
| 0 | p | 1 | no | p |
| 1 | i | 1 | yes | p i |
| 2 | z | 2 | yes | p i z |
| 3 | z | 4 | no | p i zz |
| 4 | a | 4 | yes | p i zz a |

The output is `p i zz a`, with a space before the i, the first z and the a, all counted in the original string.
