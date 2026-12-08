A binary string is a string made only of the characters `0` and `1`.

A substring of a binary string is *balanced* when it has the same number of zeros and ones, and its zeros form one unbroken block while its ones form one unbroken block. So a balanced substring is either some zeros followed by the same number of ones, or some ones followed by the same number of zeros.

Given a binary string `s`, return how many balanced substrings it contains. Count each position where a balanced substring starts and ends separately, so two equal substrings at different places count twice.

## Constraints

- `1 <= s.length <= 10^5`
- `s[i]` is either `0` or `1`.
