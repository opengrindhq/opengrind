A word ladder turns one word into another, one letter at a time. Each move changes exactly one letter of the current word, and the word you move to must be on the list `word_list`. The starting word, `begin_word`, does not need to be on the list.

The ladder must finish on `end_word`, so `end_word` has to be on the list as well.

Given `begin_word`, `end_word` and `word_list`, return the number of words in the shortest ladder from `begin_word` to `end_word`, counting both ends. Return 0 if no ladder exists.

## Constraints

- `1 <= begin_word.length <= 10`
- `end_word` and every word in `word_list` have the same length as `begin_word`
- `1 <= word_list.length <= 5000`
- Every word uses only lowercase English letters
- `begin_word != end_word`
- All words in `word_list` are unique
