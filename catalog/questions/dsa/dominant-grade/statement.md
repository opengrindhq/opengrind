Each grade in the string is one of `A`, `B`, `C`, `D`, `E` or `F`, where `A` is the highest grade and `F` the lowest.

Split the grades into two sides. The high side is `A`, `B` and `C`. The low side is `D`, `E` and `F`.

Return one grade as a single character:

- If the high side has more grades than the low side, return the highest grade on the high side that appears in the string.
- If the low side has more grades than the high side, return the highest grade on the low side that appears in the string.
- If both sides have the same number of grades, return the highest grade that appears in the string at all.

## Constraints

- `1 <= len(grades) <= 100000`
- every character of `grades` is one of `A` to `F`
