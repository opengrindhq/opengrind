## Convert both times and subtract

Two clock times are hard to subtract. An hour has 60 minutes, 12 comes before 1, and the end may be on the next day.

The plainest way avoids subtracting. Start at the first time and move the clock on one minute at a time, counting, until it shows the second. That is correct, and it takes at most 1439 moves. But each move needs the clock's rules: 59 goes to 00, 12 goes to 1, and am and pm swap at 12:00. That is a lot of code for one small answer.

### One number for each time

We want a number we can subtract. So work out how many minutes after midnight each time is: hours × 60 + minutes.

The hour needs care. On the clock, 12 comes first in each half of the day: 12am, 1am, 2am. So 12 must count as 0, and `hour % 12` does that. It leaves 1 to 11 as they are. Then a pm time adds 12 hours.

The picture below does this for both times of the second example. Watch the 12 of `12:45am`.

<figure data-figure="convert"></figure>

Noon works the same way. `12:00pm` gives 12 % 12 = 0, then 0 + 12 = 12, which is 720 minutes.

### When the end is on the next day

Now subtract the start from the end. If the end is later in the day, that gap is the answer in minutes. If it is earlier, the gap is negative.

The picture below takes `5:00pm-4:00am`. Watch which 4:00am the subtraction finds, and which one we want.

<figure data-figure="wrap"></figure>

So a negative gap needs one more day, 1440 minutes. In Python, `gap % 1440` does this with no `if`, because that remainder is never negative. This is modular arithmetic.

Do the same for the second example: 45 − 1410 = −1365. Add 1440 to get 75 minutes, and 75 ÷ 60 = 1.25 hours.

### Why it's correct

Adding a whole day never changes what the clock shows, so we still land on the end time. The remainder is always from 0 to 1439. So it is the first time the clock shows the end, at or after the start. A gap that is already in that range stays as it is: two equal times give 0.

The near miss is to stop at the subtraction. On `5:00pm-4:00am` it returns −13 hours, but the answer is 11.

There is a second trap in C++, Java and JavaScript. Their `%` keeps the minus sign, so −780 % 1440 is still −780. Add 1440 and take the remainder again, or call `Math.floorMod` in Java.

### Cost

Each text is at most 15 characters, and the sums are the same few for any input. That is O(1) time and O(1) space. Moving minute by minute is O(1) too, since a day never grows. What we save is up to 1439 moves, and all the rules for moving the clock.
