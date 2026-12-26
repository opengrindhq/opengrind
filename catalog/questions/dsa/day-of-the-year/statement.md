You get `date`, a date in the Gregorian calendar (the everyday one), written as `YYYY-MM-DD`. Return the number of the day within that year. January 1 is day 1, and each following day adds one.

<figure data-figure="question"></figure>

The date is always a real one, so February 29 only appears in a leap year.

## Constraints

- `date.length == 10`
- `date[4]` and `date[7]` are `-`, and every other character is a digit
- The date falls between `1900-01-01` and `2019-12-31`, both included
