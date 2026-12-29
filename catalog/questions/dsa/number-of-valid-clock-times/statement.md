A clock shows the time as `hh:mm`, from `00:00` to `23:59`.

You are given a string `time` in that form. Some of its digits can't be read, and each of those is written as `?`. A `?` could be any digit from 0 to 9.

Return how many real clock times the string could be. A real time has an hour from 00 to 23 and a minute from 00 to 59.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `time` has 5 characters, in the form `hh:mm`.
- Each of the four digits is `?` or a digit from 0 to 9. The third character is always `:`.
- At least one real time fits the string. If nothing is hidden, the answer is 1.
