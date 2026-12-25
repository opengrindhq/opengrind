You get a list of words, a list of single letters, and a score for each letter of the alphabet. `score[0]` is the score of `a`, `score[1]` the score of `b`, and so on up to `z`.

Choose some of the words to write. Each entry of `words` can be written at most once, and each entry of `letters` can be used at most once. So a word with two `d`s needs two `d`s from `letters`. You don't have to use every letter.

A word scores the sum of its letters' scores. Return the greatest total score of the words you write. If no word can be written, return 0.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 14`
- `1 <= words[i].length <= 15`
- `1 <= letters.length <= 100`
- `score.length == 26`, and `0 <= score[i] <= 10`
- Words and letters use only lowercase English letters. The same word can appear more than once in `words`; each copy can be written once.
