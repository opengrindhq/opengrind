Each entry in a list is a fixed-width code of 15 characters describing one passenger.

- Positions 0 to 9 hold the passenger's phone number.
- Position 10 holds the gender, `M`, `F` or `O`.
- Positions 11 and 12 hold the age as two digits.
- Positions 13 and 14 hold the seat.

Return how many passengers are strictly older than 60.

## Constraints

- `1 <= details.length <= 100`
- `details[i].length == 15`
- Every character of `details[i]` is a digit, except position 10, which is `M`, `F` or `O`.
- No two passengers share a phone number or a seat.
