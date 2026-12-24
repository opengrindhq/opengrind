Design a data structure that stores a list of distinct words. Given a word, it should say whether changing exactly one of its letters gives a word from the list.

Implement the `MagicDictionary` class:

- `MagicDictionary()` creates an object with nothing stored yet.
- `build_dict(dictionary)` stores a list of distinct words. It is called once, before any search.
- `search(search_word)` returns `true` if changing exactly one letter of `search_word` to a different letter gives a stored word, and `false` otherwise.

A change replaces one letter, so the length of the word stays the same. A search word may itself be stored. It doesn't match itself, but it can still match another stored word.

<figure data-figure="question"></figure>

## Constraints

- `1 <= dictionary.length <= 100`
- `1 <= dictionary[i].length <= 100`
- `1 <= search_word.length <= 100`
- Every word holds only lowercase English letters.
- At most 100 calls are made to `search`.
