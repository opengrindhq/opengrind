You are given a string `s` of lowercase English letters. Count the substrings of `s` that have length greater than 1 and are special palindromes.

A substring is a special palindrome in one of two cases:

- All of its characters are the same.
- Its length is odd, its middle character is different, and every other character is the same.

For example, `cdc` is a special palindrome, but `cdcc` is not. Substrings count separately when they start at different positions, even if their letters match.

Return the number of special palindromic substrings in `s`.

## Constraints

- `1 <= s.length <= 10000`
- `s` contains only lowercase English letters
