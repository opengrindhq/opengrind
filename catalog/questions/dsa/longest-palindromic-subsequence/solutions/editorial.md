## Try every subsequence

Each letter is either kept or deleted, so every choice gives one string made of some of the letters. Check each one, and keep the longest that reads the same both ways.

This is correct, but a string of 1,000 letters has 2¹⁰⁰⁰ choices. The time is O(2ⁿ · n), which is only practical for a handful of letters.

## Fill a table over every piece

Ask a smaller question first. For each piece of the string, from start `i` to end `j`, find the longest palindrome you can make from the letters in that piece. Call that the value of the piece.

A single letter has value 1. For a longer piece, look at its two end letters.

- If they match, a palindrome can keep both. Its inside is the best palindrome of the piece with both ends removed, so the value is that value plus 2. Keeping both ends is never worse, since the inside can always be made as good as it could be.
- If they differ, at most one of them can be kept. The value is then the larger of the values for the piece without its left end and the piece without its right end.

Fill the table for short pieces first, since each entry needs entries for shorter pieces. The answer is the value of the whole string.

Take `abcda`, the first example. The ends are a and a, which match. The piece with both ends removed is `bcd`. Its value is 1, since its letters are all different. So the whole string has value 1 + 2 = 3, as in a b a.

The table has n² entries, and each one takes constant work, so the time is O(n²). The table takes O(n²) space. The space can be cut to O(n) by keeping only the row for the piece one letter shorter, but that is not needed at these limits.
