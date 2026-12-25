The abbreviation of a word is its first letter, then the number of letters between the first and the last, then its last letter. So `deer` becomes `d2r`. A word of one or two letters is its own abbreviation, so `ox` stays `ox`.

Build a class `ValidWordAbbr`:

- `ValidWordAbbr(dictionary)` takes a list of words. The same word may appear in it more than once. The list never changes after that.
- `is_unique(word)` returns false if some dictionary word has the same abbreviation as `word` and is a different word. Otherwise it returns true.

`word` may or may not be in the dictionary. A copy of `word` in the dictionary never makes the answer false.

The picture shows the dictionary and the calls of the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= dictionary.length <= 3 * 10^4`
- `1 <= dictionary[i].length <= 20`
- `1 <= word.length <= 20`
- Every word uses only lowercase English letters.
- `is_unique` is called at most `5000` times.
