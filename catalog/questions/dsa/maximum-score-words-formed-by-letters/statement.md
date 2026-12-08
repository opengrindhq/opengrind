You get a list of words, a list of single letters, and a score for each letter. The scores come as 26 numbers: `score[0]` is the score of `a`, `score[1]` the score of `b`, and so on up to `z`.

You may write any collection of the words, using each word at most once. Each letter in `letters` can be used at most once. Writing a word uses one letter for each letter of the word, so a letter repeated in a word needs that many copies in `letters`. A word's score is the sum of the scores of its letters, and the total score is the sum over the words you write. Letters you do not use cost nothing.

Return the largest total score you can make. Writing no words scores 0.

## Constraints

- `1 <= words.length <= 14`
- `1 <= words[i].length <= 15`
- `1 <= letters.length <= 100`
- `score.length == 26`, and `0 <= score[i] <= 10`
- Every word and every letter uses only lowercase English letters, and each entry of `letters` is a single letter.
