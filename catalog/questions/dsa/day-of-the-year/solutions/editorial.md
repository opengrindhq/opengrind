## Add the earlier months, then the day

The year, month and day sit in fixed places in the text, so read them as numbers. The day number is the sum of the lengths of every month before the given one, plus the day of the month.

Only February changes length. It has 29 days in a leap year and 28 otherwise. A year is a leap year when it divides by 4, with one exception: a century year (one ending in 00) is a leap year only when it also divides by 400. So 2000 is a leap year, and 1900 is not.

Build the month lengths for the year, sum the ones before the given month, and add the day.

On the third example, `2000-07-04`, the year is a leap year, so February has 29 days:

| Month | Days | Running total |
|---|---|---|
| January | 31 | 31 |
| February (leap year) | 29 | 60 |
| March | 31 | 91 |
| April | 30 | 121 |
| May | 31 | 152 |
| June | 30 | 182 |

July has 4 days, so the answer is 182 + 4 = 186. The work is a fixed twelve-entry table and a few divisions, so it takes constant time and space.
