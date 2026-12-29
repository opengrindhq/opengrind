You are given a string `num` of digits, which spells a number. One step deletes any one digit. The digits you keep stay in their order and spell a new number.

Return the fewest steps that leave a number divisible by 25.

- 0 is divisible by 25.
- Deleting every digit is allowed, and counts as leaving 0.
- The number left may start with zeros: `025` is read as 25.

<figure data-figure="question"></figure>

## Constraints

- `1 <= num.length <= 100`
- `num` contains only the digits `0` to `9`.
- `num` doesn't start with `0`, unless it is just `0`.
