You are given a string `s`. Build a new string from its characters by repeating the following round until every character of `s` has been used:

1. Take the smallest character that is still left, and add it to the end of the result.
2. Keep climbing: take the smallest remaining character that is larger than the one you just added, and add it. Repeat until no such character is left.
3. Take the largest character that is still left, and add it to the end of the result. It may equal the one you just added.
4. Keep descending: take the largest remaining character that is smaller than the one you just added, and add it. Repeat until no such character is left.

Smaller and larger mean earlier and later in the alphabet. Copies of a character are identical, so it doesn't matter which one you take. If the characters run out in the middle of a round, stop there.

<figure data-figure="question"></figure>

Return the built string.

## Constraints

- `1 <= s.length <= 500`
- `s` consists of lowercase English letters only.
