## Read each age and count those above 60

Every passenger code has the same layout. The ten phone digits come first, then the gender letter, then the two-digit age, then the seat. So the age always sits at the same two places, positions 11 and 12.

For each code, read those two characters as one number. If it is above 60, add one to the count. Ages of exactly 60 are not counted, because the statement asks for strictly more.

Walk through the example `["3456789012F6104", "1200000001M6010"]`:

| Code | Age characters | Age | Above 60? | Count |
|---|---|---|---|---|
| `3456789012F6104` | `61` | 61 | yes | 1 |
| `1200000001M6010` | `60` | 60 | no | 1 |

The answer is 1.

Each code is read once, with one slice and one comparison, so the time is O(n) and the extra space is O(1).

Two near misses fail. Counting at least 60 includes passengers exactly 60. Looking only at the tens digit misses the ages from 61 to 69, because their tens digit is 6.
