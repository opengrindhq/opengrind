A string `text` is a sequence of words separated by single spaces. Every word is made of lowercase letters.

Look for places where the word `first` is directly followed by the word `second`, and some word follows that pair. For each such place, record the word that comes right after `second`. A pair that has no word after it does not count.

Return the recorded words in the order they appear in `text`. A word may appear in the result more than once.

## Constraints

- `1 <= text.length <= 1000`
- `text` has no leading or trailing spaces, and words are separated by single spaces.
- `1 <= first.length, second.length <= 10`
- `first` and `second` are made of lowercase letters.
