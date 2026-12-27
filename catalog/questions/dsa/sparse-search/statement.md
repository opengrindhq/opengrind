You are given an array of strings `words` and a string `target`. Some strings in `words` may be empty, and those can be anywhere in the array. The others are words. The words are all different and in alphabetical order, so `ca` comes before `cat`.

<figure data-figure="question"></figure>

Return the index of `target` in `words`. Empty strings count as positions. If no word equals `target`, return -1.

## Constraints

- `1 <= words.length <= 10^4`
- Each string in `words` is empty or has at most 20 lowercase letters
- `1 <= target.length <= 20`
- `target` has only lowercase letters
