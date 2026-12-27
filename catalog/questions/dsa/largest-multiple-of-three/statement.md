You get a list of digits, each from 0 to 9. A digit can appear more than once.

Choose at least one of them, put them in any order, and join them into one number. Each entry of the list can be used once. Return the largest number you can make that divides evenly by three.

<figure data-figure="question"></figure>

The number can be very long, so return it as a string. Write it without extra leading zeros: if every digit you keep is zero, return `"0"`. If no choice gives a number that divides by three, return an empty string.

## Constraints

- `1 <= digits.length <= 10^4`
- `0 <= digits[i] <= 9`
