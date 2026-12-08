## Convert hour and minutes to minute units

A clock face has 60 minute ticks around 360 degrees, which means each minute tick corresponds to `360 / 60 = 6` degrees.

We can express both hands in terms of minute units. The minute hand sits at `minutes`. The hour hand sits at `(hour % 12) * 5` minutes on the hour mark, plus an additional `minutes / 12` minutes of progress towards the next hour. The distance between them in minute units is `abs(hour_minutes - minutes)`. Multiplying this distance by 6 degrees converts it to degrees, and taking `min(angle, 360 - angle)` gives the smaller angle. This takes O(1) time and O(1) space.

## Direct angles from 12 o'clock

Alternatively, calculate the angle of each hand directly relative to the 12:00 mark (0 degrees):
- The minute hand moves 360 degrees in 60 minutes, which is `360 / 60 = 6.0` degrees per minute: `min_angle = minutes * 6.0`.
- The hour hand moves 360 degrees in 12 hours (720 minutes), which is `360 / 12 = 30.0` degrees per hour, plus `30 / 60 = 0.5` degrees per minute: `hour_angle = (hour % 12) * 30.0 + minutes * 0.5`.

The angular separation is `diff = abs(hour_angle - min_angle)`. Since the clock is a 360-degree circle, the two hands split the circle into two angles summing to 360 degrees. The smaller angle is `min(diff, 360.0 - diff)`.

Walkthrough on `hour = 1`, `minutes = 20`:
- `min_angle = 20 * 6.0 = 120.0` degrees.
- `hour_angle = (1 % 12) * 30.0 + 20 * 0.5 = 30.0 + 10.0 = 40.0` degrees.
- `diff = abs(40.0 - 120.0) = 80.0` degrees.
- `min(80.0, 360.0 - 80.0) = min(80.0, 280.0) = 80.0` degrees.

Both the time and space complexity are O(1).
