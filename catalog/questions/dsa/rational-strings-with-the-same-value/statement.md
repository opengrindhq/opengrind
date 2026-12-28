You are given two strings, `s` and `t`. Each writes a number that is zero or more, in decimal form, with these parts in order:

- An integer part of one to four digits, such as `7` or `1024`.
- Optionally, a dot, then a non-repeating part of zero to four digits, such as `.5`, `.0042` or just `.`.
- Optionally, after that, a repeating part: one to four digits in round brackets, such as `(6)` or `(0042)`. These digits repeat forever.

A repeating part always has a dot somewhere before it. So `7`, `7.`, `4.25`, `0.(7)` and `5.1(2)` are all valid, and `5.1(2)` means 5.1222 and so on.

<figure data-figure="question"></figure>

Return `true` if `s` and `t` write exactly the same number, and `false` otherwise.

## Constraints

- Each part is made only of digits.
- `1 <= length of the integer part <= 4`
- `0 <= length of the non-repeating part <= 4`
- `1 <= length of the repeating part <= 4`, when there is one
- The integer part has no leading zeros, except the single digit `0`. The other two parts may start with zeros.
