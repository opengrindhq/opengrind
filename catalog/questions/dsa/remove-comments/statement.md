Here is a program in a C-style language, given as a list of lines. Remove its comments and return what is left, in the same line-by-line format.

There are two kinds of comment:

- A line comment starts with `//`. It and the rest of its line are removed.
- A block comment starts with `/*` and runs up to the next `*/`. The search for that `*/` begins after the opening `/*`, so `/*/` does not close the comment it opens. A block comment can cover several lines. Read the lines in order, left to right.

The comment that starts first takes effect. A `//` inside a block comment does nothing, and so does a `/*` inside a line comment or inside another block comment. A `*/` outside any block comment is plain text.

Line breaks inside a block comment are removed together with the text. So the text on either side of a block comment that ends partway through a line joins up into one line. A line that is empty after the removal is dropped. A line that holds only spaces is kept.

Return the resulting lines, in order.

## Constraints

- `1 <= source.length <= 100`
- `0 <= source[i].length <= 80`
- `source[i]` contains only printable ASCII characters, with no quote characters.
- Every `/*` is eventually closed by a `*/`.
