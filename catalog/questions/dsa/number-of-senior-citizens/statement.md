You are given a list of codes, `details`. Each code describes one passenger and is always 15 characters long. Counting positions from 0:

- Positions 0 to 9 hold the passenger's phone number.
- Position 10 holds the gender: `M`, `F` or `O`.
- Positions 11 and 12 hold the age as two digits, so an age of 5 is written `05`.
- Positions 13 and 14 hold the seat number.

<figure data-figure="question"></figure>

Return how many passengers are strictly older than 60. A passenger aged exactly 60 is not counted.

## Constraints

- `1 <= details.length <= 100`
- `details[i].length == 15`
- Every character of `details[i]` is a digit, except position 10, which is `M`, `F` or `O`.
- No two passengers share a phone number.
