You must travel along `n` roads, in order, to reach a meeting. Road `i` is `dist[i]` kilometres long. You travel at `speed` kilometres per hour, and the meeting starts in `hours_before` hours.

After each road except the last, you rest until the next whole hour. If the clock already shows a whole hour, that rest takes no time.

You may skip any of these rests. Then you set off on the next road straight away, even partway through an hour.

<figure data-figure="question"></figure>

Return the fewest rests you must skip to arrive no later than `hours_before` hours after you set off. Return -1 if you would be late even when you skip every rest.

## Constraints

- `1 <= n == dist.length <= 1000`
- `1 <= dist[i] <= 10^5`
- `1 <= speed <= 10^6`
- `1 <= hours_before <= 10^7`
