You are given two lists of lowercase words, `start_words` and `target_words`. No letter appears twice in the same word.

You can make a new word from a start word in two steps:

1. Add exactly one letter that the start word does not already have.
2. Rearrange all the letters in any order, or leave them as they are.

<figure data-figure="question"></figure>

Return how many words in `target_words` can be made this way from some word in `start_words`. A target word counts once, even if more than one start word can make it. If the same word appears twice in `target_words`, each one counts. Start words are not used up, so one can make many targets.

## Constraints

- `1 <= start_words.length, target_words.length <= 5 * 10^4`
- `1 <= start_words[i].length, target_words[j].length <= 26`
- Every word uses only lowercase English letters.
- No letter occurs more than once in any word of `start_words` or `target_words`.
