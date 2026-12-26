A string `text` holds words separated by single spaces.

You are given two words, `first` and `second`. Find every place in `text` where `first` is directly followed by `second`, and record the word that comes right after them. If no word comes after them, record nothing for that place.

Only whole words count. `first` and `second` may be the same word, and two places may share a word.

Return the recorded words in the order they appear in `text`, repeats included. If there are none, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= text.length <= 1000`
- `text` holds lowercase English letters and single spaces between words, with no space at the start or end.
- `1 <= first.length, second.length <= 10`
- `first` and `second` hold only lowercase English letters.
