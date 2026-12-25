## Choose the lights that are on

We know how many lights are on, but not which ones. Different lights show different times, and we need them all.

The direct way is to try every choice of lights. Take the ten lights in a fixed order: four for the hour, then six for the minute. Pick one, then pick the next only from the lights after it. Stop when `turned_on` lights are picked, and read the time from the two sums.

The picture below shows every choice for two lights. The row is the first light picked, and the column is the second. Watch how each row gets shorter, and look for the one pair that isn't a time.

<figure data-figure="every-pair"></figure>

Picking only later lights means each set of lights comes up once. So no time is missed, and none is listed twice.

The trap is the last check. Hour lights 4 and 8 add up to 12, which this watch never shows. Minute lights can also reach 60 or more. Without the check, the first example gets `12:00` as an extra answer.

This is backtracking: a function picks a light, calls itself for the rest, then tries the next light instead. Ten lights have 2¹⁰ = 1,024 sets, so it makes at most 1,024 calls. Apart from the answer, it needs space only for its open calls, at most eleven.

## Count the lights in every time

Building times from lights gives some that aren't real. Turn it round: start from the real times, and ask how many lights each one needs.

A light is worth 1, 2, 4, 8 and so on. Those are the places of a binary number. So the lit lights of a number are the ones in its binary form, also called its set bits. The picture below counts them for three times.

<figure data-figure="count-lights"></figure>

There are only 12 × 60 = 720 real times, so we can check them all. For each time, add the ones of the hour and the ones of the minute. Keep the time if the total is `turned_on`.

The picture below checks four of the hours for the first example, where two lights are on. Watch what each hour leaves for the minute to light. Hour 7 already lights three, so none of its times can pass.

<figure data-figure="check-times"></figure>

### Why it is correct

Every time the watch can show is checked exactly once, so none is missed or repeated. A number has only one binary form, so each time has one light count. And no check for a real hour is needed, because the loops never leave the real range.

Two slips are easy here. Let the hour loop reach 12, and five lights also gives `12:07`. Print the hour with two digits, and three lights gives `01:03` where the answer is `1:03`.

### Cost

The two loops always make 720 checks, whatever the input. Counting ones takes at most six steps. So the time is constant, O(1). Apart from the answer, it stores a few numbers, so the extra space is O(1) too.

Both approaches are fast on a watch this small. This one is simpler to get right, with no recursion and no times to reject.
