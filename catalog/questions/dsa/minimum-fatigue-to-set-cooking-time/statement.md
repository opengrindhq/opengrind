A microwave timer is set with at most four key presses. The first two digits are the minutes and the last two are the seconds. If you press fewer than four keys, zeros fill the front, so `4 2` means `0042`.

Each pair of digits can be anything from 0 to 99. So a time can often be typed in more than one way: 150 seconds is 1 minute 90 seconds, or 2 minutes 30 seconds.

Your finger starts on the key `start_at`. Moving it to a different key costs `move_cost`, however far apart the keys are. Staying on the same key costs nothing. Each press costs `push_cost`. The fatigue of a list of presses is everything its moves and presses cost.

You may type zeros in front. Each one counts as a press like any other and does not change the time.

<figure data-figure="question"></figure>

Return the least fatigue needed to set the timer to exactly `target_seconds` seconds.

## Constraints

- `0 <= start_at <= 9`
- `1 <= move_cost, push_cost <= 10^5`
- `1 <= target_seconds <= 6039`
