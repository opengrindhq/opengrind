A word is valid for a puzzle when both of these hold:

- the word contains the puzzle's first letter, and
- every letter in the word is also one of the puzzle's letters.

Each puzzle has seven different lowercase letters. The first letter of the puzzle is the one at position 0.

Given a list of `words` and a list of `puzzles`, build a list with one entry per puzzle. The entry at position `i` is how many entries of `words` are valid for `puzzles[i]`. A word that appears more than once in `words` counts once for each copy.

## Constraints

- `1 <= words.length <= 10^5`
- `4 <= words[i].length <= 50`
- `1 <= puzzles.length <= 10^4`
- `puzzles[i].length == 7`
- `words[i]` and `puzzles[i]` use only lowercase English letters
- No letter repeats inside a puzzle
