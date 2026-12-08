You get a list of digits, each from 0 to 9. Choose at least one of them, in any order, and join them into one number. Return the largest such number that divides evenly by three.

The number can be very long, so return it as text. Write it without unneeded leading zeros: if every digit you keep is a zero, return `"0"`. If no choice of digits gives a number that divides by three, return an empty string.

## Constraints

- `1 <= digits.length <= 10^4`
- `0 <= digits[i] <= 9`
