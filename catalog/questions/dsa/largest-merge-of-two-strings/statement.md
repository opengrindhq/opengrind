You are given two strings, `word1` and `word2`. Build a new string, `merge`, one letter at a time.

At each step, remove the first letter of either string and add it to the end of `merge`. You can only take from a string that still has letters. Stop when both strings are empty.

Return the lexicographically largest `merge` you can build. That is the one that comes last in dictionary order:

- At the first position where two strings differ, the one with the later letter in the alphabet is larger.
- If one string is the beginning of the other, the longer one is larger.

<figure data-figure="question"></figure>

## Constraints

- `1 <= word1.length, word2.length <= 3000`
- `word1` and `word2` consist only of lowercase English letters
