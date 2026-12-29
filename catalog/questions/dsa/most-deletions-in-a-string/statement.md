You have a string `s` of lowercase letters. In one operation you may do either of these:

- Delete the whole string that is left.
- Delete its first `i` letters, if those `i` letters are the same as the `i` letters right after them. The number `i` must be at least 1 and at most half the length of the string that is left, rounded down.

<figure data-figure="question"></figure>

After each operation, the string is whatever is left. Return the largest number of operations you can use to delete all of `s`.

## Constraints

- `1 <= s.length <= 4000`
- `s` contains only lowercase English letters.
