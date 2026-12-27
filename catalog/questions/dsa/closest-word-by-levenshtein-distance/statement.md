You are given a word, `query`, and a list of candidate words, `words`. Return the candidate closest to `query`.

The distance between two words is the fewest single-letter edits that turn one into the other. One edit does one of these:

- inserts a letter anywhere in the word
- deletes a letter
- replaces one letter with another

<figure data-figure="question"></figure>

If several candidates share the smallest distance, return the one that comes first alphabetically.

The query and the candidates can be empty. The list can hold the same word more than once.

## Constraints

- `0 <= query.length <= 20`
- `1 <= words.length <= 1000`
- `0 <= words[i].length <= 20`
- `query` and every word use only the lowercase letters `a` to `z`.
