Write an iterator over the pieces of a string.

Build it from a text and a single delimiter character. The pieces are the parts of the text between delimiter characters, read from left to right. Each call to next returns the next piece as a string, and has_next tells whether a piece is left.

The class is SplitIterator. has_next returns true while at least one piece has not been returned yet. next returns the next piece. Call next only when has_next is true.

Each delimiter splits the text, so consecutive delimiters give empty pieces, and so does a delimiter at the start or at the end. Text with no delimiter has one piece, the whole text. Empty text has one piece, the empty string.

## Constraints

- `0 <= text.length <= 10^5`
- `delimiter` is a single character.
- `text` may contain any characters, including the delimiter.
