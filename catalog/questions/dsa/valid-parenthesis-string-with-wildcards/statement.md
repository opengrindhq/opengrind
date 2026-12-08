You get a string made only of the characters `(`, `)`, `[`, `]`, `{`, `}` and `X`. Each `X` stands for one bracket of your choice, any of the six.

Decide whether you can replace every `X` so that the string becomes a valid bracket sequence: every opening bracket is closed by the same kind of bracket, in the right order, and nothing is left open.

Return `True` if that is possible and `False` if it is not.

## Constraints

- `1 <= len(s) <= 20`
- `s` contains only the characters listed above.
