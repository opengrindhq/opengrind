## Step one day at a time

Months have different lengths, and February's length depends on the year. So we can't just add `days` to the day and be done.

The simplest way is to do what a wall calendar does. Add 1 to the day. If the month has no such day, go to day 1 of the next month. If there is no such month, go to January of the next year. The picture below adds the one day of the second example.

<figure data-figure="one-day"></figure>

Every round moves to the very next date, so the answer is right. But `days` can be a billion, and that means a billion rounds. The time is O(days), which is far too slow. The space is O(1).

## Take off whole years, then whole months

Most of those rounds cross years we don't care about. We know how many days a year has, so we can take a whole year off at once.

**Turn the date into one number, its position in the year, and add the days to that.** 1 January has position 1. If the position is past the end of the year, take the whole year off and count from the next 1 January.

<figure data-figure="years"></figure>

When the position fits in the year, the year is found. The months work the same way: take off January, then February, until the position fits. What is left is the day. The picture below runs the third example.

<figure data-figure="months"></figure>

### Why it is correct

Taking off a year moves where we start counting by exactly that year's days. So the position always points at the same date. We take a year or a month off only when the position is past its last day, so we never go too far.

A position equal to the length still fits: it is the last day. Taking the year off then would leave day 0. The test `across-2000` catches that, because its answer is 31 December.

### Which years are leap years

A year divisible by 4 is a leap year, but a year divisible by 100 is one only if it also divides by 400. The next picture runs the test `century-trap` without that exception.

<figure data-figure="century"></figure>

### A billion days

A billion days is still about 2.7 million years to take off one by one. But the leap year rule repeats every 400 years, so any 400 years in a row hold the same number of days. We call that stretch a cycle, and one division skips all the whole cycles.

<figure data-figure="cycle"></figure>

The code does this first. A cycle never changes the month or the day, not even 29 February, because the year 400 years later is a leap year too. A shorter stretch such as 100 years won't do: some hold 24 leap days and some 25.

### Cost

After the skip, at most 400 years and 11 months are taken off, however large `days` is. So the time is O(1), and the space is O(1). That is a few hundred rounds in place of a billion.
