You are given a string `s` of digits.

A repeat is a place where a digit equals the digit right before it. Three equal digits in a row, such as `777`, hold two repeats.

A piece of `s` is one or more digits that sit next to each other. A piece is semi-repetitive when it holds at most one repeat.

<figure data-figure="question"></figure>

Return the length of the longest semi-repetitive piece of `s`.

## Constraints

- `1 <= s.length <= 50`
- `s` contains only the digits `0` to `9`
