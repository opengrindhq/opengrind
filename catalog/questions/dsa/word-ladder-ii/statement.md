A chain of words changes one letter at a time. Each step turns a word into another word that differs from it in exactly one letter position, and the new word must be on the list, so `end_word` has to be on the list too. The start word may or may not be on the list.

Given `begin_word`, `end_word` and `word_list`, return every shortest chain of steps from `begin_word` to `end_word`. Each chain is a list of words that starts with `begin_word` and ends with `end_word`. Return an empty list if no chain exists. The order of the chains in the result doesn't matter.

## Constraints

- `1 <= begin_word.length <= 5`
- `end_word.length == begin_word.length`
- `1 <= word_list.length <= 500`
- `word_list[i].length == begin_word.length`
- All words are lowercase English letters.
- `begin_word != end_word`
- All words in `word_list` are unique.
- The combined length of all the returned chains is at most `10^5`.
