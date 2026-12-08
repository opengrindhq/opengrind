A sentence is a list of tokens joined by single spaces, with no space at either end. Each token is either a word of lowercase English letters, or a number: digits with no leading zero, from 1 to 99.

Given a sentence `s`, look only at its numbers, in the order they appear. Return `true` if each number is bigger than the number before it. Return `false` otherwise. A tie is not bigger, so two equal numbers make the answer `false`.

## Constraints

- `3 <= s.length <= 200`
- `s` holds lowercase letters, digits and spaces.
- `s` has between 2 and 100 tokens, separated by single spaces.
- `s` has at least two numbers.
- Every number is from 1 to 99, with no leading zeros.
- `s` has no leading or trailing spaces.
