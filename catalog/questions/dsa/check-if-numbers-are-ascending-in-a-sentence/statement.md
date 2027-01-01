A sentence is a list of tokens joined by single spaces. Each token is either a word of lowercase English letters or a number from 1 to 99, written in digits.

You are given a sentence `s`. Look only at its numbers, in the order they appear. Return `true` if every number after the first is bigger than the number before it, and `false` otherwise. Two equal numbers in a row make the answer `false`.

<figure data-figure="question"></figure>

## Constraints

- `3 <= s.length <= 200`
- `s` has between 2 and 100 tokens, separated by single spaces.
- `s` has at least two numbers.
- Every number is from 1 to 99, with no leading zeros.
- `s` has no leading or trailing spaces.
