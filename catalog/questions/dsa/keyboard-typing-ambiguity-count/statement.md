On a faulty keyboard, each letter you type may appear once, or several times in a row. No letter goes missing, and the order never changes.

Given the string `s` that appeared, count the distinct original strings that could have produced it.

<figure data-figure="question"></figure>

An original string has at least one letter. It may have equal letters next to each other, so `s` itself always counts.

Return the count modulo 1,000,000,007.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters.
