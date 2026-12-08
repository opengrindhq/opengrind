Build a table that converts a range of Fahrenheit temperatures to Celsius, returned as a list of strings (nothing is printed).

Given three integers `start`, `end` and `step`, take each Fahrenheit value `F` that is `start`, `start + step`, `start + 2 * step` and so on, up to and including `end`. For each one, compute its Celsius value as `(F - 32) * 5 / 9`, rounded down to an integer (toward negative infinity).

Return one string per value, in the order the values are visited. Each string is `F`, a single space, then the Celsius value.

## Constraints

- `1 <= start <= end <= 10000`
- `1 <= step <= 50`
