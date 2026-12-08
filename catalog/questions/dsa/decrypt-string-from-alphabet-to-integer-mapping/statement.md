You get a string `s` made of digits and `#` signs. Each letter is written as a number:

- `a` to `i` are written as `1` to `9`.
- `j` to `z` are written as `10#` to `26#`. The hash sign always comes straight after the two digits.

The letters are written one after another, with no gaps. Turn `s` back into the word it stands for. The string always has exactly one meaning.

## Constraints

- `1 <= s.length <= 1000`
- `s` is made only of digits and `#`.
- `s` is always a valid code: every `#` comes straight after two digits that make a number from 10 to 26, and every other digit is from 1 to 9 (a `0` appears only as the second digit before a `#`). So there is exactly one reading.
