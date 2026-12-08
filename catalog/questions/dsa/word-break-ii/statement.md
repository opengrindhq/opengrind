You are given a string `s` and a list of words `word_dict`. Cut `s` into one or more pieces so that every piece is a word from the list. A word can be used as many times as you like.

Each way of cutting `s` gives a sentence: its pieces joined by single spaces. Return every sentence that the cuts can make. The sentences may come back in any order. If no cut works, return an empty list.

## Constraints

- `1 <= s.length <= 20`
- `1 <= word_dict.length <= 1000`
- `1 <= word_dict[i].length <= 10`
- `s` and every word in `word_dict` are lowercase English letters.
- Every word in `word_dict` is different from the others.
- Every test is built so that the sentences together come to at most 10^5 characters.
