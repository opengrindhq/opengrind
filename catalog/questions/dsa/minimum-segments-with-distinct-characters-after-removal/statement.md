You are given a string `s` of lowercase letters. Pick one letter from `a` to `z` and delete every copy of it from `s`. The other letters keep their order, and the parts on either side of a deleted letter join up.

<figure data-figure="question"></figure>

Then cut the string that is left into segments. A segment is one or more letters in a row, and no segment may hold the same letter twice. Every letter that is left belongs to exactly one segment.

Return the fewest segments you can get by choosing the letter well.

- If nothing is left, there are 0 segments.
- You may pick a letter that is not in `s`. Then nothing is deleted.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters.
