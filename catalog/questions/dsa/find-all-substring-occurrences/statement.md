You get a string `s` and a list of `words`. For each word, find every position in `s` where that word starts. Positions are 0-based. Occurrences may overlap each other.

Return one list per word, in the same order as `words`. Each list holds that word's starting positions in ascending order. A word that does not occur gets an empty list.

## Constraints

- `1 <= len(s) <= 1000`
- `1 <= len(words) <= 30`
- `1 <= len(word) <= 1000` for each word
- Matching is case-sensitive, and spaces count as ordinary characters.
