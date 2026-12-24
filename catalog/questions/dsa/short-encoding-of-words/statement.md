You have a list of words made of lowercase letters. Pack them all into one string, using the character `#` as a marker.

<figure data-figure="question"></figure>

- The string ends with a `#`.
- You read a word by picking a position in the string and going forward until the next `#`. The characters before that `#` are the word.
- Every word in the list must be readable this way. Two words may share characters.
- A word can appear in the list more than once. It needs to be readable only once.

Return the length of the shortest string that works, counting the markers.

## Constraints

- `1 <= words.length <= 2000`
- `1 <= words[i].length <= 7`
- `words[i]` consists of lowercase letters only.
