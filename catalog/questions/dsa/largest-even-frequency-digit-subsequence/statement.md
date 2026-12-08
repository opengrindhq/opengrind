You are given a string `digits` made only of the characters `0` to `9`. Delete any of its characters, keeping the rest in their original order. What remains is a candidate when it has at least one digit, its first digit is not `0`, and every digit from `0` to `9` appears an even number of times in it. Zero appearances count as even.

Return the largest candidate as a string of digits, comparing candidates by their value as numbers. If there is no candidate, return `0`.

## Constraints

- `1 <= digits.length <= 10^5`
- every character of `digits` is a digit from `0` to `9`
