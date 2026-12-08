You have a string `s` and a limit `repeat_limit`. Build a new string from the letters of `s`. You may leave letters out, and you do not have to use them all. The new string is valid when no letter appears more than `repeat_limit` times in a row.

Return the largest valid string you can build. One string is larger than another if, at the first position where they differ, it has the later letter of the alphabet. If one string is the start of the other, the longer one is larger.

## Constraints

- `1 <= repeat_limit <= s.length <= 10^5`
- `s` contains only lowercase English letters.
