## Add the earlier months, then the day

Months have different lengths, and February's changes with the year. So the day number can't be read straight off the date.

The simple way is to start at January 1 and count one day at a time until you reach the date. It is correct, but it takes up to 366 steps. At each one the code must also ask whether a new month begins, and that needs the length of every month anyway.

If you know the lengths, you can add a whole month at once. Every month before the date's month is over, so all its days count. That is at most 11 additions instead of 366 steps. Both are a fixed amount of work. The real gain is shorter code with less to get wrong.

### How long is February?

The other eleven months never change length. February has 28 days, or 29 in a leap year.

A year is a little shorter than 365 and a quarter days. An extra day every fourth year is almost right, but it adds slightly too many. So the calendar takes three of them back in every 400 years. A year that divides by 4 is a leap year, except a century year (one that ends in 00), which must divide by 400.

The picture below asks these questions about four years. Watch how far each year gets before it is settled.

<figure data-figure="february"></figure>

### Add it up

Read the year, month and day from their fixed places in the text. Write down the twelve lengths, with the right one for February. Start the total at the day, then add the length of every earlier month.

The picture below does this for `2000-07-04`.

<figure data-figure="walk"></figure>

This is correct because every day up to the date is in one of two places. It is in an earlier month, which is counted in full, or it is in the date's own month. The day of the month counts those. No day is in both.

For a date in January there are no earlier months. The loop never runs, and the answer is the day itself.

### The traps

**Stopping at "divides by 4".** The picture below does this on `1900-03-01`. It returns 61, and the answer is 60.

<figure data-figure="too-many-days"></figure>

**Giving February 28 days every year.** On `2000-03-01` that returns 60, and the answer is 61. Dates in January and February hide this mistake, so test a date in March.

**Adding the date's own month as well.** The month is not over yet, so only its day counts. In most languages the list of lengths starts at position 0, so the earlier months end at position `month - 2`. On `1900-01-01` one month too many gives 32 instead of 1.

### Cost

There are at most 11 additions and three divisions, whatever the date. That is O(1) time. The list always holds twelve lengths, so it is O(1) space.
