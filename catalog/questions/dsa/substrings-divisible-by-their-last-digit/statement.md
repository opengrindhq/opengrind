You get a string `s` of digits. A substring is a run of one or more neighbouring digits, and its value is the number it spells. It may start with zeros: `07` has the value 7.

<figure data-figure="question"></figure>

A substring counts when its last digit is not `0` and its value is divisible by that last digit.

Return how many substrings count. The same value at two different places counts twice.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the digits `0` to `9`
