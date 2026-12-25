You are given a program in a C-style language, as a list of lines. Remove its comments and return the lines that are left, in order.

There are two kinds of comment:

- A **line comment** starts with `//`. It runs to the end of its line.
- A **block comment** starts with `/*` and runs to the next `*/`, which may be on a later line. The search for that `*/` begins after the opening `/*`, so `/*/` does not close the comment it opens.

<figure data-figure="question"></figure>

Read the text from left to right, line by line. The comment that starts first takes effect:

- Inside a block comment, `//` and `/*` mean nothing.
- Inside a line comment, `/*` and `*/` mean nothing.
- Outside every comment, `*/` is plain text.

A block comment also removes the line breaks inside it. So the text before it and the text after it join into one line.

After the removal, drop every line that is empty. Keep a line that holds only spaces.

## Constraints

- `1 <= source.length <= 100`
- `0 <= source[i].length <= 80`
- `source[i]` contains only printable ASCII characters, with no quote characters.
- Every block comment that opens is closed by a later `*/`.
