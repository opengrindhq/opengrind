## Try every minute value

One time can be typed in more than one way, and the way a clock would show it is not always the cheapest. So before we count any fatigue, we need every way to type the time.

### Find the ways

Say the time is 150 seconds. Once we pick the minutes, the seconds have no choice: they are whatever is left. With 1 minute, 90 seconds are left. With 2 minutes, 30 are left.

What is left must fit in two digits, so it has to be from 0 to 99. The picture below tries 0, 1, 2 and 3 minutes. Watch which dots land on the green stretch.

<figure data-figure="ways"></figure>

Only 100 minute values exist, so the code tries them all and keeps the ones that fit. At most two do.

### Price each way

A way to type the time fixes the keys and their order. Nothing is left to decide, so we walk the finger along the keys and add up the cost. A press is always paid. A move is paid only when the next key is not the one under the finger.

What about the zeros in front? 1 minute 90 seconds is `0190` on the display, but `1 9 0` sets the same time. A zero in front adds a press, and it can't save a move. The finger still has to reach the first real digit. So we drop those zeros.

The picture below walks both ways for 150 seconds, with the finger starting on 2. A move costs 3 and a press costs 1. Watch the first key of each way.

<figure data-figure="walk"></figure>

Both ways have three presses. The second one starts on the key the finger is already on, so it pays one move fewer and wins, 9 against 12.

The finger must go back to `start_at` before the second way is priced. If it stayed on the last 0, the first key would cost a move and the second way would come out as 12 too.

### Why it is correct

Every way to type the time has some minute value from 0 to 99, and we try each one. The seconds follow from it, and dropping the zeros in front gives its cheapest list of keys. So the cheapest way is among the ones we price.

The usual slip is to keep only seconds under 60, as a clock does. The picture below runs that on 600 seconds, with the finger on 9. A move and a press cost 1 each.

<figure data-figure="clock"></figure>

It returns 6, but 9 minutes 60 seconds costs 5.

### Cost

There are always 100 minute values, and each way has at most four keys. That amount of work never grows with the input, so this is O(1) time. We keep at most two ways and a few numbers, so it is O(1) space.

A shortcut skips the search. The only candidates are `target_seconds // 60` minutes with what remains, and one minute less with 60 more seconds. Check that both pairs fit in 0 to 99. It is a little faster, but it is easier to get wrong.
