You are given a string `s` of decimal digits. It is a palindrome: it reads the same from left to right and from right to left.

Rearrange its digits to make another palindrome that is greater than `s`. If there are several, return the smallest of them.

<figure data-figure="question"></figure>

Use every digit of `s`, each as many times as it appears in `s`. The answer has the same length as `s`, and it may begin with `0`.

If no greater palindrome can be made, return the empty string.

## Constraints

- `1 <= s.length <= 100000`
- `s` contains only the digits `0` to `9`
- `s` is a palindrome
