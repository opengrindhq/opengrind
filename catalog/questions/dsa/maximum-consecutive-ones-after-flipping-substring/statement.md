You are given a string `s` made only of the characters `0` and `1`, and a whole number `k`.

Make one edit. Pick any `k` neighbouring characters of `s` and turn every `0` among them into a `1`. The ones among them stay as they are, and so does everything outside them.

<figure data-figure="question"></figure>

Return the length of the longest block of neighbouring `1`s the string can have after the edit.

## Constraints

- `1 <= k <= s.length <= 10^5`
- `s` contains only the characters `0` and `1`.
