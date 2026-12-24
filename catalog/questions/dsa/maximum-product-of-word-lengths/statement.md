You are given a list of words, `words`. Pick two of them, at different positions, that have no letter in common.

The score of the pair is the length of one word times the length of the other. Return the highest score any such pair can have. If every two words share a letter, return `0`.

<figure data-figure="question"></figure>

A letter that appears twice in a word counts twice in its length. The same word can appear more than once in the list.

## Constraints

- `2 <= words.length <= 1000`
- `1 <= words[i].length <= 1000`
- `words[i]` contains only the lowercase letters `a` to `z`.
