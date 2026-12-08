You are given a string `s` and a list of words `dictionary`. A word can be made from `s` when you can delete some letters of `s`, keep the rest in their original order, and read the word from what is left.

Return the longest word in `dictionary` that can be made from `s`. If several such words have the same longest length, return the one that comes first alphabetically. If no word can be made from `s`, return an empty string.

## Constraints

- `1 <= s.length <= 1000`
- `1 <= dictionary.length <= 1000`
- `1 <= dictionary[i].length <= 1000`
- `s` and `dictionary[i]` consist of lowercase English letters.
