You have a string `s` of lowercase English letters. You may use either of two operations, as many times as you like, or not at all.

- Pick a position `i` and let `c` be the letter there. Delete the nearest copy of `c` to the left of `i`, if there is one.
- Pick a position `i` and let `c` be the letter there. Delete the nearest copy of `c` to the right of `i`, if there is one.

The string gets shorter after each deletion, so positions are counted in the string as it is at that moment.

Return the length of the shortest string you can reach.

## Constraints

- `1 <= s.length <= 100`
- `s` contains only lowercase English letters
