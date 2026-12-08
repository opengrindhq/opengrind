A microwave timer takes at most four digit presses. It reads the digits as minutes and seconds: the first two digits are minutes and the last two are seconds. A list of fewer than four presses is padded with zeros on the left, so the presses `4 2` mean `0042`. The cooking time is the minutes times 60 plus the seconds.

Each field holds any value from 0 to 99, so a time can often be typed more than one way. For example, 150 seconds can be typed as 1 minute and 90 seconds, or as 2 minutes and 30 seconds.

Your finger starts on the key `start_at`. Moving the finger to a different key costs `move_cost`. A key you are already on costs nothing to reach. Each press costs `push_cost`. The fatigue of a list of presses is the total of its moves and its presses.

You may press `0` first, but it adds a press and does not change the time.

Return the least fatigue needed to enter a cooking time of exactly `target_seconds` seconds.

## Constraints

- `0 <= start_at <= 9`
- `1 <= move_cost, push_cost <= 10^5`
- `1 <= target_seconds <= 6039`
