You are given a list of `words` and a list of `puzzles`. Each puzzle is seven different lowercase letters.

A word fits a puzzle when both of these hold:

- The word contains the puzzle's first letter.
- Every letter of the word is one of the puzzle's seven letters. The word may use a letter more than once.

For each puzzle, count the words that fit it. Return the counts in a list, in the same order as `puzzles`. The same puzzle may appear more than once. If a word appears several times in `words`, count every copy.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 10^5`
- `4 <= words[i].length <= 50`
- `1 <= puzzles.length <= 10^4`
- `puzzles[i].length == 7`
- `words[i]` and `puzzles[i]` use only lowercase English letters
- No letter repeats inside a puzzle
