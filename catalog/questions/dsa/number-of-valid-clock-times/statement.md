A clock shows the time as `hh:mm`, running from `00:00` to `23:59`.

`time` is a five-character string in that layout. Some of its characters are `?` marks, standing for digits that cannot be read. Each mark may stand for any single digit, 0 through 9.

Count the real clock times that the string could stand for. A time is real when its hour is at most 23 and its minute is at most 59.

## Constraints

- `time` has length 5 and is in the form `hh:mm`.
- Each of the four digits is either `?` or a digit from 0 to 9.
- The known digits can be completed to a real time.
