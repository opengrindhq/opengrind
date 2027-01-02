A clock time is written as `hh:mm`: two digits for the hour, a colon, then two digits for the minute. Some of the digits may be hidden, each shown as `?`.

<figure data-figure="question"></figure>

Replace every `?` with a digit from 0 to 9 so that the result is a real clock time. A time is real when its hour runs from 00 to 23 and its minute from 00 to 59.

Return the latest real time you can make, in the same `hh:mm` format.

## Constraints

- `time` has exactly five characters. The middle one is a colon, and each of the others is a digit or `?`.
- At least one real time can be made from `time`.
