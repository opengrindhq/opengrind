You have a string `word` (indexed from `0`) and an integer `k`.

Every second you must do two things, in this order: drop the first `k` characters of `word`, then tack `k` characters of your choice onto the end. The characters you add don't have to match the ones you dropped.

Return the least number of seconds, greater than zero, after which `word` is exactly what it was at the start.

## Constraints

- `1 <= word.length <= 50`
- `1 <= k <= word.length`
- `word` has only lowercase English letters
