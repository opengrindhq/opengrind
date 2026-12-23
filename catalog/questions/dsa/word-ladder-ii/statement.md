A chain turns `begin_word` into `end_word`, one letter at a time. Each step changes exactly one letter, and the word it makes must be in `word_list`.

<figure data-figure="question"></figure>

Return every shortest chain. Each chain is a list of words that starts with `begin_word` and ends with `end_word`. The chains may come in any order. Return an empty list if there is no chain.

`begin_word` may or may not be in `word_list`. `end_word` must be in it to be reached.

## Constraints

- `1 <= begin_word.length <= 5`
- `end_word` and every word in `word_list` have the same length as `begin_word`
- `1 <= word_list.length <= 500`
- Every word uses only lowercase English letters
- `begin_word != end_word`
- All words in `word_list` are unique
- The returned chains hold at most `10^5` words in total
