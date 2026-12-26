You get a string `s` made of digits and `#` signs. Each letter is written as a number:

- `a` to `i` are written as `1` to `9`.
- `j` to `z` are written as `10#` to `26#`: two digits, then a hash sign.

The letters are written one after another, with no gaps. Return the word that `s` stands for.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 1000`
- `s` is made only of digits and `#`.
- `s` is always valid: every `#` comes straight after two digits that make a number from 10 to 26, and every other digit is from 1 to 9. So a `0` appears only as the digit just before a `#`, and `s` stands for exactly one word.
