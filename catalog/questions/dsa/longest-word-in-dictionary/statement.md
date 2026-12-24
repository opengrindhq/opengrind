You are given a list `words`. A *prefix* of a word is its first few letters, from one letter up to all but the last. The prefixes of `cat` are `c` and `ca`.

A word is *buildable* when every prefix of it is also in the list. A one-letter word has no prefixes to find, so it is always buildable.

<figure data-figure="question"></figure>

Return the longest buildable word. If several share the longest length, return the one that comes first alphabetically. If no word is buildable, return an empty string.

The same word may appear more than once in the list.

## Constraints

- `1 <= words.length <= 1000`
- `1 <= words[i].length <= 30`
- `words[i]` contains only lowercase English letters.
