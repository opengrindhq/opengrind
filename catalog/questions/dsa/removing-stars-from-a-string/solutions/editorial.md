## Cut out the first star each round

Find the leftmost star. Every letter before it is still standing, so the letter right before it is the one it cancels. Delete that pair and repeat until no star is left.

Each round scans the string and shifts everything after the pair. With many stars the string is rescanned again and again: O(n²) time, O(n) space for the list.

## Keep standing letters in a list

Walk the string once and keep the standing letters in order. A letter goes on the end of the list. A star removes the letter at the end, because that is the nearest standing letter to its left. The newest letter is always the first one a star meets.

Each character is added or removed once: O(n) time, O(n) space.

Walk through `xy**z*`:

| Character | Action | Standing letters |
|---|---|---|
| x | add | x |
| y | add | x y |
| * | cancel y | x |
| * | cancel x | none |
| z | add | z |
| * | cancel z | none |

Nothing is left, so the answer is the empty string.
