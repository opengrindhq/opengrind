You are given a `date` as text. It has three parts with one space between them: the day, the month and the year.

- The day is a number from 1 to 31 with its suffix, such as `1st`, `2nd`, `3rd`, `4th` or `11th`. A day below ten has one digit.
- The month is the first three letters of its English name, with a capital first letter: `Jan`, `Feb`, and so on up to `Dec`.
- The year has four digits.

Return the same date in the form `YYYY-MM-DD`: the year, the month as a number, and the day, with a dash between them. The month and the day always have two digits, so a value below ten gets a 0 in front.

<figure data-figure="question"></figure>

## Constraints

- `date` is a real date written this way.
- The year is between `1900` and `2100`.
