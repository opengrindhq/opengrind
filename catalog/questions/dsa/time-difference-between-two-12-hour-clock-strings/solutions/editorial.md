## Convert to minutes and subtract with wraparound

A 12-hour clock is hard to do sums with. It says 12 before it says 1, and it shows every hour twice a day.

The simplest way is to do what the clock does. Start at `first` and move on one minute at a time, counting, until the clock shows `second`. That is correct, but every minute must handle the change of hour and the switch between `am` and `pm`. It can also take 1,439 steps.

Most of those steps only add one. If each time were a single number, one subtraction would count them all at once.

### One number for each time

Count the minutes that have passed since midnight. First find the full hours: `am` adds nothing, and `pm` adds 12. Then multiply by 60 and add the minutes.

The picture below does this for both times of the first example. Watch which row and which box each time falls in.

<figure data-figure="to-minutes"></figure>

The hour written 12 needs care. It is the first hour of its half of the day, so it counts as 0. The remainder `% 12` does this: it turns 12 into 0 and leaves 1 to 11 alone. The second example has both of these hours, with no colon in either time.

<figure data-figure="twelves"></figure>

### The trip forward

Now subtract: `difference = finish - start`. When `second` is later in the day, that is already the answer. When it is earlier, the difference is negative.

The picture below puts two days on one line. Watch where the next 2:45am is.

<figure data-figure="forward"></figure>

A day has 1,440 minutes, so the missing piece is always 1,440. Taking the remainder, `difference % 1440`, covers both cases without an `if`. This is modular arithmetic. In C++, Java and JavaScript, `%` can give a negative result. C++ and JavaScript add 1,440 and take the remainder again. Java has `Math.floorMod`.

### Why it's correct

Both totals are from 0 to 1,439, so the difference is from -1,439 to 1,439. If it is zero or more, `second` is still to come today, or is now. If it is negative, one more day makes it positive and less than 1,440. Either way we stop at the first `second` we meet. Equal times give 0, which is `00:00`, not a full day.

The code then splits the forward trip, `gap`. `gap // 60` is the hours and `gap % 60` is the minutes, each padded to two digits.

The trap is to drop the minus sign with `abs`. That measures the distance between the two times, whichever way it runs. From 11pm to 1am it breaks:

<figure data-figure="backward"></figure>

### Cost

The strings have at most seven characters, and the rest is a few sums. That is O(1) time and O(1) space. Counting minute by minute is O(1) too, since a day never grows. What we save is up to 1,439 steps and the rules for each change of hour.
