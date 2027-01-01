You are given a date as text, `date`, in the form `yyyy-mm-dd`: four digits for the year, two for the month and two for the day.

Write the year, the month and the day in base 2, and return them in the same order with a hyphen between them.

Base 2 uses only the digits 0 and 1. From the right, the places are worth 1, 2, 4, 8 and so on. No part of the answer has zeros in front, even when the month or the day has one in `date`.

<figure data-figure="question"></figure>

## Constraints

- `date` has exactly 10 characters, with hyphens at positions 4 and 7, counting from 0.
- `date` is a valid calendar date from `1900-01-01` to `2100-12-31`, both included.
