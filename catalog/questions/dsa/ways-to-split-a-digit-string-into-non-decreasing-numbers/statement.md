Someone wrote down a list of positive integers, one after another, with nothing between them. The result is a string of digits, `num`.

The numbers in the list never decrease from left to right, so two neighbours may be equal. No number starts with a zero. The list may hold just one number.

<figure data-figure="question"></figure>

Count the different lists that could have made `num`, and return the count modulo 10^9 + 7. If no list could have made it, return `0`.

## Constraints

- `1 <= num.length <= 3500`
- `num` contains only the digits `0` to `9`.
