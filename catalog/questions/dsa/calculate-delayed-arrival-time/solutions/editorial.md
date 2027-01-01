## Move the clock one hour at a time

Adding a delay is easy until it runs past the end of the day. The clock has no hour 24. After 23 it shows 0.

The simplest way is to do what the clock does. Start at the arrival hour and move on one hour for each hour of delay. Whenever the next hour would be 24, write 0 instead.

The picture below does this for the second example: due at 20, and 10 hours late. Watch what comes after 23.

<figure data-figure="one-hour"></figure>

It is correct, because it copies the clock hour by hour. It loops once for each hour of delay, so it is O(`delayed_time`) time and O(1) space. Here that is at most 24 steps, which is fast. But most of those steps only add one. We can add them all at once.

## Add the delay and wrap the clock

Add the whole delay first: 20 + 10 = 30. That counts the hours since midnight on the day the train was due. Hour 30 falls in the next day, and we want its hour on the clock.

A clock shows the same hour again after 24 hours. So a full day can come out of the total without changing what the clock reads.

The picture below puts the next day under the day the train is due. Hours in the same place look the same on the clock. Watch where 30 lands, and what is in that place above it.

<figure data-figure="same-place"></figure>

Taking out every full day is the remainder after dividing by 24, written `total % 24`. This is called modular arithmetic.

### Why it's correct

The remainder is always from 0 to 23, so it is an hour the clock can show. It differs from the total by whole days only, so it is the same hour. A total under 24 has no full day in it and stays as it is: 9 + 6 = 15, and `15 % 24` is 15.

You can also write this with an `if`. The largest total is 23 + 24 = 47, so there is never more than one day to take out. The trap is the test. With `total > 24`, a train due at 10 and 14 hours late breaks it:

<figure data-figure="stuck-at-midnight"></figure>

The test must be `total >= 24`. The remainder needs no test, because `24 % 24` is already 0.

### Cost

One addition and one remainder, whatever the delay. That is O(1) time and O(1) space.
