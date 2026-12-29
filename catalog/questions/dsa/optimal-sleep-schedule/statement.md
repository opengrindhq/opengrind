A day has `hours` hours, numbered `0` to `hours - 1`. After the last hour, the count goes round to hour 0 again.

`sleeps` holds one number for each night, in order. On night `i` you sleep either `sleeps[i]` hours or `sleeps[i] - 1` hours, and you wake that many hours after the night starts. When `sleeps[i]` is 1, the shorter choice is 0 hours, and you wake at the hour you started from.

The first night starts at hour 0. Every later night starts at the hour you last woke. Each night ends with one wake-up, even after 0 hours of sleep.

A wake-up is good if its hour is from `low` to `high`, both included. Choose each night's sleep, and return the largest number of good wake-ups you can have.

<figure data-figure="question"></figure>

## Constraints

- `1 <= sleeps.length <= 200`
- `1 <= hours <= 1000`
- `0 <= low <= high < hours`
- `1 <= sleeps[i] <= hours`
