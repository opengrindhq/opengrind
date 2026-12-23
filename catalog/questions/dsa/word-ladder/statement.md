A word ladder turns `begin_word` into `end_word`, one letter at a time. Each move changes exactly one letter, and the word it makes must be on the list `word_list`.

<figure data-figure="question"></figure>

Return the number of words in the shortest ladder, counting both `begin_word` and `end_word`. Return 0 if there is no ladder.

`begin_word` may or may not be on the list. `end_word` must be on it to be reached.

## Constraints

- `1 <= begin_word.length <= 10`
- `end_word` and every word in `word_list` have the same length as `begin_word`
- `1 <= word_list.length <= 5000`
- Every word uses only lowercase English letters
- `begin_word != end_word`
- All words in `word_list` are unique
