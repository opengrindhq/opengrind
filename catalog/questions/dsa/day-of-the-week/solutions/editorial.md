## Count the days from a known date

Start from 1 January 1971, which was a Friday. Add up the length of every full year from 1971 up to the given year, using 366 for leap years. Then add the length of each whole month before the given month, adding a day to February in a leap year. Then add the day of the month minus one.

The total is a number of days after a Friday. Since a week is seven days, the remainder after dividing by seven tells you how far to move along the week from Friday.

The loop runs once per year, at most about 130 times here, so this is fast enough at these limits.

## Use a fixed weekday table

The same idea can be written as one formula. Step back one year for January and February, since those months count as part of the year before in this scheme. Then add:

- the year,
- one quarter of the year, minus one hundredth of it, plus one four-hundredth of it, which counts the leap days,
- a fixed offset for the month, taken from a table of twelve numbers,
- the day of the month.

Divide the total by seven and keep the remainder. Map 0 to Sunday, 1 to Monday, and so on up to 6 for Saturday.

Take `day = 25`, `month = 12`, `year = 2000`. December has offset 4. The total is 2000 + 500 - 20 + 5 + 4 + 25, which is 2514. The remainder after dividing by seven is 1, so the answer is Monday.

This takes constant time and constant space.
