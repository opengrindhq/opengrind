Restaurants stand in a line, numbered from 1. Restaurant `j` costs `costs[j - 1]` coins.

You eat out once a day for `days` days. On day `i` you visit one of the `window` restaurants numbered `i` to `i + window - 1`. So each day the range you can choose from moves one restaurant along.

<figure data-figure="question"></figure>

You may visit the same restaurant on more than one day, and you pay its cost each time.

Return the largest total number of coins you can spend over all the days.

## Constraints

- `1 <= days <= 100000`
- `1 <= window <= 100000`
- `costs.length` is `days + window - 1`, so the last day's range ends at the last restaurant
- `0 <= costs[j] <= 10^9`
