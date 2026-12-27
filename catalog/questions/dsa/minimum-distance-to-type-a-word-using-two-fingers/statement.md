Picture the 26 uppercase letters on a keyboard drawn as a grid with six columns. The top row holds `A` to `F`, the next row holds `G` to `L`, and so on. The last row holds only `Y` and `Z`.

The distance between two keys is the number of rows between them plus the number of columns between them.

You type a word in order, with two fingers. One of the two fingers types each letter, and it must first move onto that letter's key. Moving a finger from one key to another costs the distance between them. A finger may start on any key, so its first key press costs nothing. You don't have to use both fingers.

Return the smallest total distance the two fingers must move to type the whole word.

<figure data-figure="question"></figure>

## Constraints

- `2 <= word.length <= 300`
- `word` contains only uppercase English letters.
