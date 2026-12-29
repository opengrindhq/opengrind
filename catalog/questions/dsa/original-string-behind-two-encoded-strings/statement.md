A string of lowercase English letters, the original, can be encoded like this. Cut it into non-empty pieces. Then replace some of the pieces, or none, or all, with their lengths written in digits. Join everything in order.

Two replaced pieces can sit side by side, so a run of digits can be read in more than one way. `12` can be one piece of 12 letters, or a piece of 1 and then a piece of 2.

You are given two encoded strings, `s1` and `s2`. Return `true` if some original string could be encoded as both `s1` and `s2`, and `false` if none could.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s1.length <= 40`
- `1 <= s2.length <= 40`
- `s1` and `s2` contain only lowercase English letters and the digits 1 to 9
- A run of consecutive digits in `s1` or `s2` has at most 3 digits
