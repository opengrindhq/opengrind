Picture the 26 uppercase letters on a keyboard drawn as a grid with six columns. The top row holds `A` to `F`, the next row holds `G` to `L`, and so on. The last row holds only `Y` and `Z`.

The distance between two keys is the number of rows between them plus the number of columns between them.

You type a word with two fingers. Each letter is typed by one of the two fingers, and that finger must first move onto the letter's key. Moving a finger from one key to another costs the distance between those keys. A finger may start on any key, and its first key press costs nothing. The fingers do not have to start on the first letters of the word.

Return the smallest total distance the two fingers must move to type the whole word.

## Constraints

- `2 <= word.length <= 300`
- `word` contains only uppercase English letters.
