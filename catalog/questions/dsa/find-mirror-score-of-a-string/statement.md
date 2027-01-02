You get a string `s` of lowercase letters. Every letter has a mirror, the letter at the same place counted from the other end of the alphabet: `a` and `z` mirror each other, so do `b` and `y`, and so on up to `m` and `n`.

Every index starts unmarked, and the score starts at 0. Read the string from left to right. At each index `i`, find the nearest unmarked index `j` to the left of `i` where `s[j]` is the mirror of `s[i]`.

- If there is one, mark both `i` and `j`, and add `i - j` to the score.
- If there is none, leave `i` unmarked and move on. A later letter may still pair with it.

A marked index is never used again.

<figure data-figure="question"></figure>

Return the final score.

## Constraints

- `1 <= s.length <= 10^5`
- `s` consists only of lowercase English letters.
