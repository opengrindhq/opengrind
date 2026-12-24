Several buses run trips. Bus `i` takes `time[i]` minutes for one trip.

All buses start at minute 0. Each bus starts its next trip the moment its last one ends, and no bus waits for another. A trip counts only once it is finished.

<figure data-figure="question"></figure>

Return the least number of minutes after which the buses have finished at least `total_trips` trips in all.

## Constraints

- `1 <= time.length <= 10^5`
- `1 <= time[i], total_trips <= 10^7`
