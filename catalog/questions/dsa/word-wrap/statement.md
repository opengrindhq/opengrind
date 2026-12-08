You are given a list of words, in order, and a line width. Arrange the words into consecutive lines. Put one space between two words on the same line, and never split a word across lines.

A line's length is the total of its word lengths plus one space between each pair of neighbouring words. No line may be longer than the width.

Every line costs the cube of its unused space, which is the width minus its length. Every line counts, including the last one.

Return the smallest total cost that any arrangement can reach.

## Constraints

- `1 <= words.length <= 300`
- `1 <= words[i].length <= 100`, and every word is made of lowercase letters
- `1 <= width <= 100`
- Every word is no longer than `width`
