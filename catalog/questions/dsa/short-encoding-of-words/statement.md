You have a list of words made only of lowercase letters. Build one string that holds all of them, following these rules:

- The string ends with the marker `#`.
- Each word must be readable from the string. Pick a position in the string, read forward until the next `#`, and the characters read must spell the word.
- Two words may share characters when one word is the ending of the other. A word listed twice needs to be readable only once.

Return the length of the shortest string that meets these rules for every word in the list.

## Constraints

- `1 <= words.length <= 2000`
- `1 <= words[i].length <= 7`
- `words[i]` consists of lowercase letters only.
