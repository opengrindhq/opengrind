You are given a string `s`. Clean it in two steps:

1. Change every capital letter to its small letter.
2. Remove every character that is not a letter or a digit, spaces included.

Return `true` if the cleaned text is a palindrome, meaning it reads the same forwards and backwards. Otherwise return `false`.

<figure data-figure="question"></figure>

If nothing is left after cleaning, return `true`.

## Constraints

- `1 <= s.length <= 2 * 10^5`
- `s` holds only printable ASCII characters (codes 32 to 126): letters, digits, spaces and punctuation.
