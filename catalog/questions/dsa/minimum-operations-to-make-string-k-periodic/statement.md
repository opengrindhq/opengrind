You are given a lowercase string `s`, a list `letters` of lowercase letters, and an integer `k`.

One move overwrites a single position of `s` with any letter from `letters`. The same letter can be used any number of times.

After your moves, two things must hold:

- Every character of `s` is one of `letters`. A character that isn't in `letters` can't stay.
- `s` repeats with period `k`: every character equals the one exactly `k` positions later, whenever that position exists. The length of `s` need not be a multiple of `k`.

Return the smallest number of moves needed.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 20000`, where `n` is the length of `s`
- `1 <= m <= 20000`, where `m` is the length of `letters`
- `1 <= k <= n`
- `s` contains only lowercase letters
- `letters` contains only lowercase letters, and the same letter may appear more than once
