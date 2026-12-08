A screen has `rows` lines, and each line has room for `cols` characters. You are given a sentence as a list of words. You type its words one after another, in order, starting at the top of the screen. When the last word of the sentence is typed, the next word typed is the first word again, so the sentence repeats.

Typing rules:

- A word is always typed whole. If it does not fit in the room left on the current line, it goes at the start of the next line.
- Two words on the same line are separated by one space. A line never starts with a space, and a space needs room too.
- A line never holds part of a word.

Return how many complete copies of the sentence are finished on the screen. A copy is finished when its last word is typed. A copy that is still only partly typed when the screen runs out does not count. If some word is longer than a line, no copy can ever be finished, so the answer is 0.

## Constraints

- `1 <= sentence.length <= 100`
- `1 <= sentence[i].length <= 10`
- `sentence[i]` consists of lowercase English letters.
- `1 <= rows, cols <= 2 * 10^4`
