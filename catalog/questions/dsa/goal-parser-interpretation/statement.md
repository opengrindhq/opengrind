A command is a string made of pieces, one after another with no gaps. There are three kinds of piece, and each one stands for some letters:

- `G` becomes `G`
- `()` becomes `o`
- `(al)` becomes `al`

You are given the string `command`.

<figure data-figure="question"></figure>

Decode every piece, join the results in the same order, and return the string you get.

## Constraints

- `1 <= command.length <= 100`
- `command` is made only of the pieces `G`, `()` and `(al)`. They can come in any order, and any piece can repeat.
