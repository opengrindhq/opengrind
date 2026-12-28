You are given a string `s` and a list of `words`. For each word, find every position in `s` where that word starts. Positions count from 0. Two matches of the same word may overlap, and both count.

Return one list per word, in the same order as `words`. Each list holds that word's starting positions, smallest first. A word that never appears gets an empty list. A word listed twice gets its list twice.

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(s) <= 1000`
- `1 <= len(words) <= 30`
- `1 <= len(word) <= 1000` for each word, so a word can be longer than `s`
- Upper and lower case letters are different, and a space is a character like any other.
