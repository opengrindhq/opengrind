Given a string `s`, you may repeatedly remove a subsequence of its characters that reads the same forwards and backwards. The characters need not be next to each other in `s`. Removing a subsequence of length `k` scores `k * k`. After each removal, the characters that remain close up, and you can keep removing from what is left.

Return the largest total score you can reach, over every order of removals.

## Constraints

- `1 <= s.length <= 12`
- `s` contains only lowercase English letters
