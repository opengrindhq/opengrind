## Count the earlier copies

For each position, count how many earlier positions hold the same value. Keep the value only if that count is less than two. The output is the list of kept values in order. Every count scans the list again, so the time is O(n²), and the output needs O(n) space. It is correct, but every count rescans the list, so it gets slow as the list grows.

## Keep the last two kept values

Walk the list once and build the output as you go. For each value, there are two cases.

- The output has fewer than two values, or its second-to-last value is not equal to this value. Then keep it.
- Otherwise the output already ends in two copies of this value, so skip it.

The check is enough because the input is sorted. Equal values sit together, so if the second-to-last kept value equals this one, the last kept value does too, and both copies are already in place.

Take `[-3, -3, 0, 0, 0, 4, 4, 9]`. Each row shows the output after one value is handled.

| Value | Output so far | Second-to-last kept | Action |
|---|---|---|---|
| -3 | (empty) | none | keep |
| -3 | -3 | none | keep |
| 0 | -3, -3 | -3 | keep |
| 0 | -3, -3, 0 | -3 | keep |
| 0 | -3, -3, 0, 0 | 0 | skip |
| 4 | -3, -3, 0, 0 | 0 | keep |
| 4 | -3, -3, 0, 0, 4 | 0 | keep |
| 9 | -3, -3, 0, 0, 4, 4 | 4 | keep |

The output is `-3, -3, 0, 0, 4, 4, 9`.

The loop visits each value once and does a constant amount of work for it, so the time is O(n). Apart from the output list, it keeps only a few variables, so the extra memory is O(1).
