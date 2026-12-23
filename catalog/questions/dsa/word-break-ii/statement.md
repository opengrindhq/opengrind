You are given a string `s` and a list of words `word_dict`. Cut `s` into one or more pieces so that every piece is a word from the list. The pieces use every letter of `s`, in order. A word may be used more than once.

Each way to cut `s` makes a sentence: its pieces, joined by single spaces.

<figure data-figure="question"></figure>

Return every sentence, each once, in any order. If `s` can't be cut this way, return an empty list.

## Constraints

- `1 <= s.length <= 20`
- `1 <= word_dict.length <= 1000`
- `1 <= word_dict[i].length <= 10`
- `s` and every word in `word_dict` contain only lowercase English letters.
- The words in `word_dict` are all different.
- The sentences of one test have at most 10^5 characters in all.
