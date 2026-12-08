Given a lowercase text `s`, a list `letters` of lowercase letters, and an integer `k` at least 1, we want the text to repeat with period `k`. A text repeats with period `k` when each character matches the one exactly `k` steps later.

Each move overwrites a single position with any letter taken from `letters`, and the same letter can be used repeatedly. Every letter of the finished text must come from `letters`.

Find the smallest number of moves needed.

## Constraints

- `1 <= n <= 20000`, where `n` is the length of `s`
- `1 <= m <= 20000`, where `m` is the length of `letters`
- `1 <= k <= n`
- `s` contains only lowercase letters
- `letters` contains only lowercase letters, and duplicates are allowed
