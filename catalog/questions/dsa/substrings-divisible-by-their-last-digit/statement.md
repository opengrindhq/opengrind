You get a string `s` made only of the digits `0` to `9`. A substring is a run of consecutive characters of `s`. A substring may start with zeros, so `07` is a substring whose value is `7`.

Look at the last digit of each substring. If that digit is `0`, the substring does not count. Otherwise the substring counts when its whole value is divisible by its last digit. A single nonzero digit always counts, since it is divisible by itself.

Return how many substrings count.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the digits `0` to `9`
