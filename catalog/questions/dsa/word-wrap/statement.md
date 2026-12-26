You are given a list of words and a line width. Split the words into lines, keeping them in order. Words on the same line have one space between them, and a word is never split.

A line's length is the letters of its words plus those spaces. No line may be longer than the width.

Each line costs the cube of its unused space, which is the width minus the line's length. Every line counts, including the last one.

Return the smallest total cost.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 300`
- `1 <= words[i].length <= 100`, and every word is made of lowercase letters
- `1 <= width <= 100`
- Every word is no longer than `width`
- Words may repeat
