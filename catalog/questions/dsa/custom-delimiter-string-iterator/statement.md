Write a class `SplitIterator` that returns the pieces of a text one at a time.

The delimiter is a single character. It splits the text wherever it appears, and the pieces are the parts left between, in order from left to right. No piece contains the delimiter.

- `SplitIterator(text, delimiter)` makes the iterator.
- `has_next()` returns true if at least one piece has not been returned yet, and false otherwise. It uses up no piece.
- `next()` returns the next piece as a string. It is called only when a piece is left.

A piece can be empty:

- Two delimiters in a row have an empty piece between them.
- A delimiter at the start has an empty piece before it, and one at the end has an empty piece after it.
- Empty text has one piece, the empty string.

Text without the delimiter is one piece, the whole text.

The picture below shows the text of the fourth example, `ab,,c,`, and the calls of `next` made on it.

<figure data-figure="question"></figure>

## Constraints

- `0 <= text.length <= 10^5`
- `delimiter` is a single character.
- `text` may contain any characters, including spaces and the delimiter.
