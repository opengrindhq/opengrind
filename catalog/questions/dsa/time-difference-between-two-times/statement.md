You get one text, `times`. It holds a start time, a hyphen and an end time, such as `11:30pm-12:45am`.

Each time is on a 12-hour clock: an hour, a colon, two digits for the minutes, then `am` or `pm`. `12:00am` is midnight, and `12:00pm` is noon.

Return how many hours pass from the start forward to the end, as a decimal number. If the end is earlier in the day than the start, it is on the next day. If the two times are the same, return 0.

<figure data-figure="question"></figure>

## Constraints

- Both times are written `h:mm` followed by `am` or `pm`, in lowercase and with no spaces.
- `1 <= h <= 12`, with no leading zero, and `00 <= mm <= 59`.
- The answer is at least 0 and below 24. An answer within `0.000001` of the exact one is accepted.
