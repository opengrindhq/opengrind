## Type both strings out

The simplest correct idea copies the editor. Go through a string from left to right, keeping the letters in a list. On a letter, add it. On a `#`, remove the last letter in the list, if there is one. Do this for both strings, then compare the two lists.

It is correct, and easy to check by eye. It takes O(n + m) time, and it keeps a copy of each typed text, so the extra space is O(n + m).

## Compare from the end, skipping erased letters

A `#` only erases letters to its left. So read both strings from the right instead. Keep a count of pending `#`. On a `#`, add one to the count. On a letter, if the count is above zero, the letter is erased: take off one from the count and skip it. Otherwise the letter survives, and it is the next letter of that string's final text.

Do this for both strings. Each one gives its next surviving letter, or runs out. If both run out at the same moment, the texts match. If one runs out first, or the two letters differ, they do not match.

Here is the walk through `s = "xy#z"` and `t = "xzz#"`, read from the end:

| Step | s, reading from the end | t, reading from the end | Result |
|---|---|---|---|
| 1 | z kept | # adds one pending, z erased, z kept | z and z match |
| 2 | # adds one pending, y erased, x kept | x kept | x and x match |
| 3 | no letters left | no letters left | both run out together, so true |

The time is O(n + m), since each letter is read once. The extra space is O(1): only two positions and a count are stored.
