A string is beautiful when it uses only the first `k` lowercase letters and it has no palindrome of length 2 or more. In other words, no substring of length 2 or more reads the same forwards and backwards.

Your input is a beautiful string `s` of length `n`, along with a number `k`.

Return the beautiful string of length `n` that sorts first among those sorting after `s`. Between two strings of the same length, the one holding the later letter at the first point where they differ is the one that sorts later. If no such string exists, return an empty string.

## Constraints

- `1 <= n == s.length <= 10^5`
- `4 <= k <= 26`
- `s` is beautiful.
