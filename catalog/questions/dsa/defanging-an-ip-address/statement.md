You are given `address`, a valid IPv4 address: four numbers from 0 to 255, joined by three dots.

Return the same text with every dot `.` replaced by `[.]`, a dot inside square brackets. This is called defanging: an app no longer turns the address into a link that someone can click. The digits stay as they are.

<figure data-figure="question"></figure>

## Constraints

- `address` is a valid IPv4 address.
- No number has extra zeros in front. The number zero is written `0`.
