You are given a string `digits` made only of the characters `0` to `9`. Delete any of its characters, or none, and keep the rest in their original order.

What is left is a valid number when:

- it has at least one digit,
- its first digit is not `0`,
- every digit from `0` to `9` appears in it an even number of times. Zero times counts as even.

Return the largest valid number, as a string. If there is none, return `"0"`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= digits.length <= 10^5`
- every character of `digits` is a digit from `0` to `9`
