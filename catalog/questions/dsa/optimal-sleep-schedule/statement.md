Plan sleep for `n` nights, where `n` is the length of `sleeps`. A day has `hours` hours, numbered 0 to `hours - 1`. You wake up at hour 0 before the first night.

Each night you may sleep either `sleeps[i]` hours, or one hour less (when `sleeps[i]` is 1, that means sleeping 0 hours, which is allowed). Your wake-up time is your start time plus the hours you slept, counted around the day, so it is always between 0 and `hours - 1`.

Each night ends with one wake-up, so there are `n` wake-ups in all. A wake-up is good if it falls in the window from `low` to `high`, both included. Choose each night's sleep to make the number of good wake-ups as large as possible, and return that number.

## Constraints

- `1 <= sleeps.length <= 200`
- `1 <= hours <= 1000`
- `0 <= low <= high < hours`
- `1 <= sleeps[i] <= hours`
