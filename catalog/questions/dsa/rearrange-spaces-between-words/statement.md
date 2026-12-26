You are given one line of text. It is made of words, each one or more lowercase letters, and neighbouring words are separated by one or more spaces. The line may also start or end with spaces. There is always at least one word.

Change how the spaces are laid out so that every pair of neighbouring words has the same number of spaces between them, and that number is as large as possible. If the spaces cannot be shared out exactly, the leftover spaces go at the end of the line. If there is only one word, all the spaces go after it. The total number of spaces stays the same, so the new line is exactly as long as the old one.

Return the new line.

<figure data-figure="question"></figure>

## Constraints

- `1 <= text.length <= 100`
- `text` contains only lowercase English letters and spaces.
- `text` contains at least one word.
