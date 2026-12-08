A command is written as a row of pieces. There are three kinds of piece: the letter `G`, an empty pair of brackets `()`, and a pair of brackets around the letters `al`, written `(al)`. A decoder maps `G` to `G`, `()` to `o`, and `(al)` to `al`.

Given a command, decode its pieces in their original order, join the results, and return the decoded string.

## Constraints

- `1 <= command.length <= 100`
- `command` is made only of the pieces `G`, `()` and `(al)`, in any order.
