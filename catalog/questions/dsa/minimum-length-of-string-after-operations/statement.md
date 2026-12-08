You are given a string `s` made of lowercase letters. You may repeat the following move as many times as you like.

Pick a position `i` in the string. If the letter at `i` also appears somewhere to the left of `i` and somewhere to the right of `i`, delete the nearest copy of that letter on the left and the nearest copy on the right. Position `i` itself stays.

Return the length of the shortest string you can end up with.

## Constraints

- `1 <= s.length <= 2 * 10^5`
- `s` consists only of lowercase English letters.
