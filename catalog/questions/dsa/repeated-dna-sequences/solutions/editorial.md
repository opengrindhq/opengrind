## Compare every pair of windows

A window is any ten letters in a row. A string of `n` letters has `n - 9` windows. Compare each window with every window after it. Two windows that match all ten letters give a repeat. Keep each matching piece once. This finds every answer, and it is correct on any input. But there are about `n² / 2` pairs: for 100,000 letters that is about 5 billion pairs, each with a ten-letter comparison. O(n²) time, O(n) space.

## Slide a twenty-bit code along the string

Give each letter a two-bit code: A is 0, C is 1, G is 2, T is 3. A ten-letter window then fits in twenty bits. Moving the window one letter to the right is a shift two bits left, an add of the new letter's code, and a mask that keeps the low twenty bits. The mask drops the oldest letter.

Walk the string once. From the tenth letter on, each window has a code. If the code was seen before, that piece repeats. Record it the first time, using the window's text, and keep going. Two windows match exactly when their codes match, so comparing numbers replaces comparing strings.

On `ACGTACGTACGTACG`, there are six windows. Windows 0 and 4 read `ACGTACGTAC`, and windows 1 and 5 read `CGTACGTACG`. The second time each code appears, its piece is recorded. The answer is those two pieces.

The time is O(n), one step per letter, and the space is O(n) for the codes seen.
