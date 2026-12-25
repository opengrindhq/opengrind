You are given a string `s` and a list of words `dictionary`. A word can be made from `s` if you can delete some letters of `s`, possibly none, and read the word from what is left. The letters you keep stay in their original order.

<figure data-figure="question"></figure>

Return the longest word in `dictionary` that can be made from `s`. If several of these words tie for longest, return the one that comes first alphabetically. If no word can be made, return an empty string.

The same word may appear more than once in `dictionary`.

## Constraints

- `1 <= s.length <= 1000`
- `1 <= dictionary.length <= 1000`
- `1 <= dictionary[i].length <= 1000`
- `s` and `dictionary[i]` consist of lowercase English letters.
