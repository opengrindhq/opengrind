You are given four digits in an array `arr`. Digits may repeat, and they come in any order.

Use each of the four digits exactly once to build a 24-hour clock time in the format `HH:MM`. `HH` is an hour from `00` to `23`, and `MM` is a minute from `00` to `59`. Both parts always have two digits, so `09:05` is the right format and `9:5` is not.

<figure data-figure="question"></figure>

Return the latest time that can be built this way. If no valid time can be built, return an empty string.

## Constraints

- `arr.length == 4`
- `0 <= arr[i] <= 9`
