Read a string and decide whether it is a palindrome once it has been cleaned up.

The cleanup has two steps. First, make every capital letter small. Second, remove every character that is not a letter or a digit, so spaces, punctuation and symbols all go. What is left is the cleaned text. It is a palindrome when it reads the same from left to right as from right to left.

<figure data-figure="question"></figure>

Given a string `s`, return `true` if its cleaned text is a palindrome, and `false` otherwise. If nothing is left after the cleanup, the answer is `true`.

## Constraints

- `1 <= s.length <= 2 * 10^5`
- `s` holds only printable ASCII characters, codes 32 to 126.
