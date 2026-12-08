You are given two lists of lowercase words, `start_words` and `target_words`. No letter appears more than once in any one word.

A target word can be made from a start word in two steps. First, add exactly one letter that the start word does not already have, at the end of the word. Second, rearrange the letters of the new word in any order.

Count the words in `target_words` that can be made this way from at least one word in `start_words`. The start words are never changed. A target word counts once, even if more than one start word could make it.

## Constraints

- `1 <= start_words.length, target_words.length <= 5 * 10^4`
- `1 <= start_words[i].length, target_words[j].length <= 26`
- Every word uses only lowercase English letters.
- No letter occurs more than once in any word of `start_words` or `target_words`.
