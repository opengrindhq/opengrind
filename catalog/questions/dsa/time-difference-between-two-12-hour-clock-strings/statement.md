Two times are given as strings on a 12-hour clock. Each one has an hour from 1 to 12, then optionally a colon and two minute digits, then `am` or `pm`. `12am` is midnight and `12pm` is noon.

Return how long it takes to go forward from `first` to `second`, as a string `HH:MM` with two digits for the hours and two for the minutes. The day repeats after midnight, so if `second` is earlier on the clock than `first`, the time runs on past midnight to reach it. If the two times are the same, return `00:00`.

<figure data-figure="question"></figure>

## Constraints

- `first` and `second` each follow the format above, with lowercase `am` or `pm`.
- The hour is from 1 to 12. Minutes, when given, are two digits from 00 to 59.
- The answer is always from `00:00` to `23:59`.
