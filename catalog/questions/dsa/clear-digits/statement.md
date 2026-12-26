You get a string `s` of lowercase letters and digits.

Repeat this step until no digit is left: find the leftmost digit, then delete it together with the nearest letter still standing on its left. Every digit takes exactly one letter, whatever its value.

Return the string that is left, with its letters in their original order. The answer may be empty.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 100`
- `s` holds only lowercase English letters and digits.
- Every digit has a letter still standing on its left when its turn comes.
