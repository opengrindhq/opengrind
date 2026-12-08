Read a string `s` that holds lowercase letters plus three control symbols: `*`, `#` and `%`. Keep a working string that begins empty. Walk through `s` one character at a time:

- A letter goes on the right end of the working string.
- `*` takes off the rightmost character. When the working string is already empty, this symbol has no effect.
- `#` glues a duplicate of the working string onto its own right end.
- `%` flips the working string front to back.

Output the working string as it stands once every character of `s` has been handled.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase letters, `*`, `#` and `%`.
- The working string never has more than 10^5 characters.
