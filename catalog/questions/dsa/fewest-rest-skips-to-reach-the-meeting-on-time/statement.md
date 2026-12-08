You must travel along `n` roads to reach a meeting. Road `i` is `dist[i]` kilometres long. You travel at `speed` kilometres per hour, and the meeting is `hours_before` hours away from the start.

After each road except the last, you rest until the next whole hour. If the clock already shows a whole hour, that rest takes no time. You may skip any of these rests: skipping one means you set off on the next road straight away, so your clock can show a fraction of an hour. Later roads then start and finish at whatever time the clock shows. The last road never needs a rest.

Return the fewest rests you must skip to reach the meeting no later than `hours_before` hours, or -1 if you cannot reach it on time even when you skip every rest.

## Constraints

- `1 <= n == dist.length <= 1000`
- `1 <= dist[i] <= 10^5`
- `1 <= speed <= 10^6`
- `1 <= hours_before <= 10^7`
