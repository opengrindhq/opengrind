You are given a string `s` of lowercase letters. A cancel means choosing two neighbouring letters that are the same and deleting both. Keep cancelling for as long as two equal letters sit next to each other.

Return the string that is left when no more cancels are possible. The result is the same whichever cancel you make first. If every letter cancels, return the empty string.

## Constraints

- `1 <= s.length <= 10^5`
- `s` consists of lowercase English letters.
