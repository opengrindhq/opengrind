You are given a calendar date, as a `year`, a `month` and a `day`, and a number of days, `days`. Return the date that comes `days` days later in the Gregorian calendar, the one in everyday use. If `days` is 0, return the same date.

<figure data-figure="question"></figure>

Do not use any built-in date or time functions. Work it out with plain arithmetic.

Return the answer as a list of three integers: `[year, month, day]`. Its year may be greater than 9999.

February has 29 days in a leap year and 28 in any other year. A year divisible by 4 is a leap year, with one exception: a year divisible by 100 is a leap year only if it is also divisible by 400.

## Constraints

- `1 <= year <= 9999`
- `1 <= month <= 12`
- `day` is a real day of that month in that year
- `0 <= days <= 10^9`
