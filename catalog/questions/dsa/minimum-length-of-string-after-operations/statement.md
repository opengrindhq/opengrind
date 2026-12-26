You are given a string `s` of lowercase letters. You may make the following move as many times as you like, or not at all.

<figure data-figure="question"></figure>

Pick a letter in the string that has a copy of itself somewhere on its left and another somewhere on its right. Delete the nearest copy on the left and the nearest copy on the right. The letter you picked stays.

Return the length of the shortest string you can end up with. If no move is possible, that is the length of `s`.

## Constraints

- `1 <= s.length <= 2 * 10^5`
- `s` consists only of lowercase English letters.
