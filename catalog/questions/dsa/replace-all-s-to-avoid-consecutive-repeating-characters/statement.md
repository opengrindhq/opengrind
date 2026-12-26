You are given a string made of lowercase letters and question marks. Each question mark is a blank that you must fill with one lowercase letter. The letters already in the string must stay exactly as they are.

Fill every question mark so that no two neighbouring characters in the result are the same letter. A question mark may sit next to any character, including another question mark.

<figure data-figure="question"></figure>

The input never has two equal letters side by side, so a valid result always exists. If more than one result works, return any of them.

Return the finished string.

## Constraints

- `1 <= s.length <= 100`
- `s` contains only lowercase English letters and `?`.
- No two neighbouring letters in `s` are equal.
