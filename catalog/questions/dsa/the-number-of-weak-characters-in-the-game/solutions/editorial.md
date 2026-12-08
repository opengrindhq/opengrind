## Compare every pair of characters

For each character, look through every other character. If one has a higher attack and a higher defense, the first character is weak, and there is no need to look further. Otherwise it is not weak.

This is correct and simple. It makes up to n² comparisons, which is about 10 billion for 100,000 characters: O(n²) time and O(1) space.

## Sort by attack, then sweep with a running maximum

Sort the characters by attack, from low to high. For characters with the same attack, put the higher defense first. Then walk from the end of the list, which is the highest attack, and keep the highest defense seen so far.

When a character is reached, every character with a higher attack has already been seen, so the running maximum is the best defense that could beat it on attack. Characters with the same attack come before it in the walk, but their defense is equal or lower, so they can't count. That is why equal attacks are sorted high defense first. If the current defense is below the running maximum, the character is weak.

Take the first example, `properties = [[7, 7], [3, 8], [6, 6]]`. Sorted by attack, it is `[3, 8]`, `[6, 6]`, `[7, 7]`. Walking from the end:

| Character | Defense | Running max before | Weak? | Running max after |
|---|---|---|---|---|
| [7, 7] | 7 | 0 | no | 7 |
| [6, 6] | 6 | 7 | yes | 7 |
| [3, 8] | 8 | 7 | no | 8 |

The answer is 1. Sorting costs O(n log n) time, and the walk costs O(n), with O(n) space for the sorted copy.
