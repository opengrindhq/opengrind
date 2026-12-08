You are given two strings, `word1` and `word2`. Build a new string called `merge` one letter at a time. At each step, you may take the first letter of `word1` and append it to `merge`, if `word1` is not empty. You may also take the first letter of `word2` and append it to `merge`, if `word2` is not empty. Taking a letter removes it from its string. Stop when both strings are empty.

Return the lexicographically largest `merge` you can build.

A string is lexicographically larger than another when, at the first position where they differ, its letter comes later in the alphabet. If one string is the start of the other, the longer one is larger.

## Constraints

- `1 <= word1.length, word2.length <= 3000`
- `word1` and `word2` consist only of lowercase English letters
