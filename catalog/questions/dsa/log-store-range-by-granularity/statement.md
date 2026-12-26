A service writes logs. Each log has an integer id and a timestamp. You keep the logs and answer questions of the form "which logs happened between these two times?", where the times only count down to a chosen unit.

A timestamp is a string `"Year:Month:Day:Hour:Minute:Second"`, for example `"2009:03:14:08:30:00"`. Every field has a fixed width and leading zeros: the year has 4 digits and every other field has 2.

Implement the class `LogSystem`:

- `LogSystem()` starts with no logs.
- `put(id, timestamp)` stores a log with that id and timestamp. No two calls to `put` use the same id, but different logs may share a timestamp.
- `retrieve(start, end, granularity)` returns the ids of all stored logs whose timestamp lies between `start` and `end`, both included, when every time is compared only down to `granularity`. `granularity` is one of `"Year"`, `"Month"`, `"Day"`, `"Hour"`, `"Minute"` or `"Second"`.

Comparing down to a unit means the fields smaller than that unit are ignored, in the log and in both bounds. At `"Day"`, for instance, a range from `"2009:03:14:12:00:00"` to `"2009:03:15:00:00:00"` takes in every log on 14 or 15 March 2009, at any hour. At `"Second"` the full timestamps are compared.

`retrieve` sees only the logs stored before it is called. Return the ids in ascending order. If no log matches, return an empty list.

The picture below shows the first example: three logs, then three calls to `retrieve`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= id <= 500`
- Every timestamp, `start` and `end` included, has a year from `2000` to `2017`, a month from `01` to `12`, a day from `01` to `31`, an hour from `00` to `23`, and a minute and second from `00` to `59`.
- `start <= end` when the full timestamps are compared.
- `granularity` is one of `"Year"`, `"Month"`, `"Day"`, `"Hour"`, `"Minute"`, `"Second"`.
- `put` and `retrieve` are called at most `500` times in all.
