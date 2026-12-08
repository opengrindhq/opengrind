The abbreviation of a word is its first letter, then the number of letters between its first and last letter, then its last letter. A word with at most two letters is its own abbreviation.

For example, `dog` has the abbreviation `d1g`, and `it` is its own abbreviation.

Build a class `ValidWordAbbr` that starts from a dictionary of words.

- `ValidWordAbbr(dictionary)` stores the dictionary.
- `is_unique(word)` returns true if every dictionary word with the same abbreviation as `word` is that same word. If no dictionary word shares the abbreviation, it returns true too. Otherwise it returns false.

## Constraints

- `1 <= dictionary.length <= 3 * 10^4`
- `1 <= dictionary[i].length <= 20`
- Every dictionary word and every `word` uses only lowercase English letters.
- `1 <= word.length <= 20`
- There are at most 5000 calls to `is_unique`.
