Given a calendar date (a year, a month and a day) and a number of days `days`, return the date that comes `days` days later, in the Gregorian calendar. Do not use any built-in date or time functions; work it out with plain arithmetic.

Return the answer as a list of three integers: `[year, month, day]`.

A year is a leap year when it is divisible by 4, except that a year divisible by 100 is not a leap year unless it is also divisible by 400. February has 29 days in a leap year and 28 otherwise. The answer's year may be greater than 9999.

## Constraints

- `1 <= year <= 9999`
- `1 <= month <= 12`
- `day` is a real day of that month in that year
- `0 <= days <= 10^9`
