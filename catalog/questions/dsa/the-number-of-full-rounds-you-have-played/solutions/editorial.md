## Count between the rounded boundaries

Most of a session is easy: while you stay logged in, one round follows another and each is complete. The trouble is at the two ends. You may log in after a round has begun, or log out before one is over.

### The slow way

Go through the rounds one by one. For each, ask if it starts at or after the login and ends at or before the logout. This is correct, because that is exactly what a complete round is. But a session past midnight touches two days, which is 192 rounds to ask about. Nearly all the answers are obvious.

### Put both times on one count

First make the times easy to compare. Turn each one into minutes after midnight: the hours times 60, plus the minutes.

A logout that comes out smaller than the login belongs to the next day. Add a day to it, which is 1,440 minutes. The picture below does this for the second example.

<figure data-figure="minutes"></figure>

### Only the two ends can break a round

Rounds start at every multiple of 15. So the complete rounds lie between two of those multiples:

- `first_start` is the first multiple of 15 at or after the login. Any round that began earlier was already running when you joined.
- `last_end` is the last multiple of 15 at or before the logout. Any round that ends later was still running when you left.

You were logged in the whole time between them, so every round in that stretch is complete. Each takes 15 minutes, so divide the stretch by 15.

Watch the picture below. One round is crossed out at each end, and what is left is the answer.

<figure data-figure="edges"></figure>

Moving a number up to the next multiple is called rounding up, or taking the ceiling. Moving it down is rounding down, or taking the floor. JavaScript has `Math.ceil` and `Math.floor` for the two. In C++ and Java, whole-number division already rounds down for numbers that are not negative. To round up, the code adds 14 before dividing. The Python code negates the number, divides and negates again, because Python's `//` always goes down.

A login exactly on a multiple of 15 stays where it is. In `exact-boundaries` you log in at 10:00 and see the 10:00 round from its start, so it counts.

### Midnight is an ordinary boundary

A day is 1,440 minutes, and 1,440 is a multiple of 15. So the rounds run straight through midnight, and the same subtraction works.

<figure data-figure="past-midnight"></figure>

### When no round fits

Log in and out inside one round, and the first start lands after the last end. The division gives −1. The code returns the larger of 0 and that count.

<figure data-figure="inside-one"></figure>

This is also why the day is added before the times are moved. In the picture, the last end is before the first start, though the session never reached midnight. A check made that late would add a day by mistake.

### Why the login can't move back

It is tempting to treat both ends alike and round both down. The test `logs-in-mid-round` shows the extra round this counts.

<figure data-figure="mid-round"></figure>

### Cost

There are two times to convert and a few sums to do, however long the session is. That is O(1) time. The code keeps a handful of numbers, so it is O(1) space.
