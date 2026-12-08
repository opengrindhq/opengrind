## Count the days one by one

The simplest way is to start at the earlier date and step forward one day at a time, adding one for each step, until the later date is reached. Moving to the next day means checking how many days the current month has, and rolling over to the next month or year when needed. Leap years are handled by the month length check.

The gap is at most about 47,000 days, since both dates fall in 1971 to 2100. That is a small number of steps, so this approach is fast enough. It takes O(d) time for a gap of d days and O(1) space.

## Turn each date into a day number

A date can be placed on one long line of days. Count the days from a fixed start to each date: every full year before it, every full month before it in its own year, and the day itself. The answer is the difference of the two counts, made positive.

Take `2000-02-27` and `2000-03-01`. Both counts include all the days of the years before 2000 and the days of January. The count for 27 February adds 31 for January and 27 for the day itself. The count for 1 March adds 31 for January, 29 for February (2000 is a leap year), and 1 for the day. The difference is 3.

This takes O(1) time and O(1) space. The only subtle part is the leap-year rule: a year is leap if it is divisible by 4, unless it is divisible by 100, unless it is also divisible by 400.
