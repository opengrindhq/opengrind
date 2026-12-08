You are given a string `s` made of lowercase letters and digits.

Repeat this step until no digits are left: find the leftmost digit, delete it, and delete the nearest letter still standing to its left.

Return the string that remains. You can assume the input is such that every digit can be removed this way.

## Constraints

- `1 <= s.length <= 100`
- `s` consists only of lowercase English letters and digits.
- Every digit has a letter still standing to its left when its turn comes.
