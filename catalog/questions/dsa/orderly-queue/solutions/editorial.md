## One choice of letter: rotations

When k is 1, the only move takes the first letter to the end. Repeating that rotates the string, and every rotation can be reached. So the answer is the smallest rotation. Build each rotation by slicing the string at a starting point, and keep the smallest. Time is O(n^2) for a string of n letters, and space is O(n). That is fast enough for 1000 letters.

## Two or more choices: sort

When k is at least 2, any order of the letters can be reached, so the answer is the letters sorted.

The reason is short. Let the string start with letters x and y. Move y, the second letter, to the end, then move x to the end. Now the string is the rest of the letters followed by y and x. Rotating the string brings the rest back to the end, leaving y and x at the front, so the first two letters have swapped. Rotations are always allowed, so any adjacent pair can be brought to the front and swapped. Adjacent swaps reach every order, so the smallest is the letters in sorted order. Time is O(n log n) and space is O(n).

## Walkthrough

Take dcab with k = 2. Moving the c to the end gives dabc. Moving the d to the end gives abcd, which is the sorted letters, and no smaller string can be reached.
