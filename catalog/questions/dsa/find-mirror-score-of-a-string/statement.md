You get a string `s` of lowercase letters. Every letter has a mirror: `a` mirrors `z`, `b` mirrors `y`, `c` mirrors `x`, and so on. A letter and its mirror are always a pair, and the mirror of a letter is never the letter itself.

Walk through the string from left to right while keeping a running score that starts at 0. At each index `i`, look for the nearest index `j` to the left of `i` that is still unmarked and holds the mirror of `s[i]`. If you find one, mark both `i` and `j`, and add `i - j` to the score. If there is none, leave `i` unmarked and move on. A marked index is never used again.

Return the final score.

## Constraints

- `1 <= s.length <= 10^5`
- `s` consists only of lowercase English letters.
