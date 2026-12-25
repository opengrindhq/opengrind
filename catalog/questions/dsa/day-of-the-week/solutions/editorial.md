## Count the days from a known date

The answer depends on every day that has passed, and years and months don't all have the same length. So start from one date whose weekday we know, and count the days from there. 1 January 1971 was a Friday.

Moving one day at a time works, but 2100 is about 47,000 days away. Whole years are bigger steps. Then add the whole months before the given month, and the days before the given day.

**Seven days later is the same weekday, so only the days past whole weeks matter.** A year of 365 days is 52 weeks and 1 day. A leap year is 52 weeks and 2 days. The picture below goes from 1971 to 1976, a year at a time. Watch how far the blue box moves.

<figure data-figure="years"></figure>

The months work the same way. Each one is four weeks and up to three days more.

<figure data-figure="months"></figure>

The answer needs only the total. The remainder after dividing it by 7 says how far to move on from Friday. On 1 January 1971 the total is 0, so the answer is Friday itself.

No day is missed, because each one is in a whole year, a whole month or the days before the date.

### Which years are leap years

A year divisible by 4 is a leap year, unless it is also divisible by 100. A year divisible by 400 is one after all. So 2000 has a 29 February and 2100 does not. The next picture runs the test `century-trap` with the rule "every fourth year".

<figure data-figure="century"></figure>

### Cost

One pass for each year, at most 129 here, and at most 11 for the months. The time grows with the number of years since 1971. The space is constant.

## Add it up in one sum

The loops add numbers we could work out directly. The years are easy, but the leap day gets in the way: it falls in the middle of the year, after February.

**Start the year in March, and the leap day becomes the last day of the year.** The months before a given 1st then always have the same lengths. So each month needs one fixed number, its offset.

<figure data-figure="march-year"></figure>

Now the count is one sum of four parts: the year, its leap days, the offset and the day. January and February use the year before, since they close it.

<figure data-figure="one-sum"></figure>

### Why it is correct

Compare any date with the day after it. The remainder moves on by 1, and after 6 comes 0, just as the weekday does. Inside a month the day adds that 1. At a new month the day goes back to 1, but the offset has grown by the old month's days past whole weeks. From February to March the year goes up by 1, the offset drops from 3 to 2, and a leap year adds its leap day. So if the sum is right for one date, it is right for every date. It is right for 29 February 2024, a Thursday, and that settles the rest.

Forgetting to step back a year is the usual mistake. The test `january-trap` catches it.

<figure data-figure="january"></figure>

### Cost

Constant time and constant space. With at most 129 years to pass, that saves very little here. It pays off when the years can be far apart. People search for this as Sakamoto's method.
