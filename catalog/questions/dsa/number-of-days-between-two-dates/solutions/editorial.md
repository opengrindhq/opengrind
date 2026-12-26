## Step from the earlier date to the later one

Months have different lengths, and February's length changes with the year. So you can't just subtract the days, months and years.

The simplest way is to do what you would do on a wall calendar. Start on the earlier date, move forward one day at a time, and count the steps. At the end of a month, go to day 1 of the next one. The picture below walks the second example.

<figure data-figure="walk"></figure>

Every day of the gap takes one step, so none is missed. If the two dates are the same, there are no steps and the answer is 0.

The time is O(d) for a gap of d days. The widest gap here is 47,481 days, so this is fast enough. The space is O(1). The waste is in stepping through whole years one day at a time.

## Work on each date by itself

**Measure both dates from the same fixed start, and the gap is one subtraction.** The days before the earlier date are in both distances, so they cancel. The distance from the start to a date is its day number.

<figure data-figure="line"></figure>

### Finding a day number

Every day up to a date is in one of three places:

- a full year before it
- a full month before it, in its own year
- its own month, where the day tells how many days have been reached

No day is in two of them, so the three add up to the day number. The picture below does this for both dates. Watch February: it counts only for the second date.

<figure data-figure="add-up"></figure>

The full years need no loop. Each has 365 days, and the leap days follow a rule. A year that divides by 4 is usually a leap year. A century year, such as 1900, is one only if it divides by 400.

<figure data-figure="full-years"></figure>

The start is the day before 1 January of year 1. Any other start would give the same gap. When the dates are in different years, the full years differ too, and the subtraction stays the same.

### Two traps

**Making every fourth year a leap year.** That works from 1971 to 2099, but 2100 is in range too. The picture below runs this on the test `century-trap`.

<figure data-figure="century"></figure>

**Trusting the order of the dates.** Nothing says that `date1` is the earlier one. The test `reversed-order` puts the later date first.

<figure data-figure="wrong-order"></figure>

So take the absolute value: drop the minus sign if there is one.

### Cost

Each date takes a few divisions and at most 11 months to add. That does not grow with the gap, so the time is O(1), and so is the space. Compared with stepping, that is about 25 additions at most instead of up to 47,481 steps. Within these limits you would hardly notice, but it matters when the dates can be thousands of years apart.
