Convert a range of Fahrenheit temperatures to Celsius.

You are given three integers `start`, `end` and `step`. Take the Fahrenheit values `start`, `start + step`, `start + 2 * step` and so on, as long as the value is at most `end`. The value `end` is included only when a step lands on it.

The Celsius value of `F` is `(F - 32) * 5 / 9`, rounded down to an integer. Rounding down always goes toward negative infinity, so `-3.3` becomes `-4`.

Return a list of strings, one for each value, in the order above. Each string is `F`, one space, then the Celsius value.

<figure data-figure="question"></figure>

## Constraints

- `1 <= start <= end <= 10000`
- `1 <= step <= 50`
