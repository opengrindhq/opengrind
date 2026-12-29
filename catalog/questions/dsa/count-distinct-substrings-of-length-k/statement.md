Given a string `password` and an integer `k`, return how many different substrings of length exactly `k` the password contains.

A substring is a run of letters that sit next to each other in the password. Substrings may overlap. Two substrings with the same letters in the same order are the same, so they count once.

<figure data-figure="question"></figure>

If `k` is longer than the password, return 0.

## Constraints

- `1 <= password.length <= 10^5`
- `1 <= k <= 100`
- `password` has only lowercase English letters.
