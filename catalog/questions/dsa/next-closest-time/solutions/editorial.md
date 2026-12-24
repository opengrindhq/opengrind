## Walk forward minute by minute

At `20:48` the next time is `22:00`, and at `23:58` it is `22:22` the following day. The next time can be minutes away or most of a day away, so we can't guess where it is.

But a day has only 1440 minutes. So move the clock on one minute at a time and read it. The first time that shows only the given digits is the answer. The picture below starts at `13:07`.

<figure data-figure="walk"></figure>

The walk meets the minutes in order, so nothing closer is ever skipped. After `23:59` it carries on from `00:00`, using the remainder after dividing by 1440.

Check the hour's digits as well as the minute's. From `19:59`, a check of the minutes alone stops at `20:11`, but there is no 2 or 0 to write. The answer is `11:11`.

**Cost.** At most 1440 steps, whatever the input, so it is O(1) time and O(1) space. The most steps are needed when all four digits are the same. Then the walk goes all the way round and stops at the given time.

## Try every arrangement of the digits

Most minutes on the walk use a digit we don't have. From `23:58` it takes 1344 steps to reach `22:22`. Instead, start from the digits and write only times that use them.

There are four slots and four choices for each. Two slots make the hour, so the digits write 4 × 4 = 16 hours. They write 16 minutes the same way. Any hour can go with any minute, so there are 16 × 16 = 256 arrangements.

Some are not on the clock. An hour of 31 or a minute of 70 is dropped before anything is paired. The picture below tries the rest for `13:07`, one hour at a time.

<figure data-figure="every-time"></figure>

How do we know which time comes first? Turn both times into minutes since midnight and subtract. That is the wait. A result below zero means the time has passed today. Its next turn is tomorrow, so add a day of 1440 minutes.

Keep the time with the shortest wait. The next picture shows only the times that take the lead. Watch the wait fall when the search reaches hour 13.

<figure data-figure="closest-gap"></figure>

### Why it is correct

Every time the digits can write is one of the 256 arrangements. We skip only the ones that are not real times. So the answer is among those we measure, and the shortest wait finds it.

The trap is a wait of zero. The given time is one of the arrangements, and subtracting it from itself gives 0. Left like that, it wins every time: `13:07` would return `13:07`. The clock shows it again only after a full day, so its wait is 1440. Then it wins only when the digits can write nothing else, as with `11:11`.

### Cost

There are never more than 256 arrangements to try, so this is O(1) time. The lists of hours and minutes hold at most 16 each, so it is O(1) space.
