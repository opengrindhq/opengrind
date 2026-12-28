You get a string `s`, a length `k`, a lowercase letter `letter`, and a number `repetition`.

Pick exactly `k` characters of `s` and keep them in their original order. The string they form is **valid** when it contains `letter` at least `repetition` times.

Return the valid string that comes first in dictionary order. To compare two strings of length `k`, find the first position where they differ. The one with the earlier letter there comes first.

<figure data-figure="question"></figure>

## Constraints

- `1 <= repetition <= k <= s.length <= 5 * 10^4`
- `s` contains only lowercase English letters.
- `letter` is a lowercase English letter that appears in `s` at least `repetition` times, so a valid string always exists.
