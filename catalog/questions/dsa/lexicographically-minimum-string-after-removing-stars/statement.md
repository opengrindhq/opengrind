You are given a string `s` of lowercase letters and stars (`*`). While `s` still has a star, repeat this:

1. Find the leftmost star.
2. Delete that star, together with the smallest letter to its left. If several copies of that letter are to its left, you may delete any one of them.

<figure data-figure="question"></figure>

Different choices can leave different strings. Return the lexicographically smallest one, the one that comes first in dictionary order. It may be empty.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters and `*`.
- Every star has at least one letter to its left that can still be deleted, so the process always finishes.
