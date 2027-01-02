You get a string `word` of digits and a positive integer `m`.

A prefix of `word` is its first digit, its first two digits, and so on, up to the whole string. Read each prefix as a whole number. Leading zeros add nothing, so `09` is 9.

Return a list as long as `word`. Entry `i`, counting from 0, is 1 when the prefix that ends at position `i` is a multiple of `m`, and 0 when it isn't. Zero is a multiple of every `m`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= word.length <= 10^5`
- `word` has only digits, from `0` to `9`
- `1 <= m <= 10^9`
