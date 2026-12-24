A screen has `rows` lines, and each line has room for `cols` characters. You are given a sentence as a list of words. Type its words in order, from the top line down. After the last word, start again from the first, for as long as there is room.

<figure data-figure="question"></figure>

- A word is never split. If it doesn't fit in the room left on a line, it goes at the start of the next line.
- One space goes between two words on the same line, and it takes one character of room. A line never starts with a space.
- A new copy of the sentence doesn't need a new line. It goes on right after the last one if there is room.

Return how many times the whole sentence is finished on the screen. A copy is finished when its last word is typed. If a word is longer than a line, typing can't get past it, and the answer is `0`.

The same word may appear more than once in the sentence.

## Constraints

- `1 <= sentence.length <= 100`
- `1 <= sentence[i].length <= 10`
- `sentence[i]` consists of lowercase English letters.
- `1 <= rows, cols <= 2 * 10^4`
