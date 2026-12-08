## Check every substring

Try every piece of the string, from every start to every end. Test each one for a palindrome and keep the longest that passes. This is correct. A string of 1000 characters has about 500,000 pieces, so the time is O(n³). The cost grows with the cube of the length, and the worst case is a long string of one repeated letter, where every piece is a palindrome and each test reads the whole piece.

## Expand around each centre

A palindrome reads the same from its middle outward. So it has a centre: a single letter for an odd length, or the gap between two letters for an even length. There are 2n - 1 centres in all.

From each centre, step outward while the letters on the two sides match. The piece you have passed over when the match fails is a palindrome. Keep the longest one.

Take `abacdfgdcaba`. The centre at position 1 (the letter `b`) gives `aba` after one step, since `a` and `a` match and then the walk runs off the start of the string. The same walk from the other `aba` at the end gives another piece of length 3. Either one is a correct answer.

Each centre spreads at most n steps, so the time is O(n²). The space is O(1). Linear-time methods exist for this problem, but at 1000 characters the quadratic walk is fast and much simpler to get right.
