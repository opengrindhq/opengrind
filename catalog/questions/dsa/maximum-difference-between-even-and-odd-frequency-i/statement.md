You get a string `s` of lowercase letters. Count how many times each letter appears in it. A letter that does not appear at all does not take part.

Pick one letter whose count is odd and one whose count is even. The score for that pair is the odd count minus the even count. Return the largest score you can get from any such pair.

The score can be negative. That happens when every odd count is smaller than every even count.

## Constraints

- `3 <= s.length <= 100`
- `s` has lowercase English letters only.
- `s` has at least one letter with an odd count and at least one letter with an even count.
