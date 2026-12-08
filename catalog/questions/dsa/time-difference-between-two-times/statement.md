A span of clock time is given as one text value. It holds a first reading, a hyphen, and a second reading. Each reading is an hour, a colon, two minute digits, and then `am` or `pm`.

The hour 12 is special: `12:xx am` falls just after midnight, and `12:xx pm` falls just after noon.

Measure how long it takes to move forward from the first reading to the second, and return that as a decimal number of hours. If the second reading shows an earlier time on the dial, it belongs to the following day. Two identical readings give 0.

## Constraints

- Each reading is `h:mm` followed by `am` or `pm`, with a hyphen between the two readings.
- `1 <= h <= 12` and `00 <= mm <= 59`.
- The result is at least 0 and below 24.