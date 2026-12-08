## Add up each prefix again

For each position, add up every entry from the start through that position, and keep the sum. Each answer is correct on its own. The trouble is the repeated work: the prefix of length 500 is added up again from scratch, even though the prefix of length 499 already held most of that sum. This is O(n²) time and O(n) space for the output. At 1000 entries it still passes, but the approach does not grow well.

## Keep a running total

Walk the list once with one number, `total`, that holds the sum so far. For each entry, add it to `total` and append `total` to the result. Each answer is the one before it plus the new entry, so no sum is ever added up twice. This is O(n) time. The only space beyond the input is the output list, so O(n).

Walk the example `[2, -1, 4]`:

| Position | Entry | total after adding | Result so far |
|---|---|---|---|
| 0 | 2 | 2 | [2] |
| 1 | -1 | 1 | [2, 1] |
| 2 | 4 | 5 | [2, 1, 5] |

The answer is `[2, 1, 5]`. Each new answer came from one addition to the total.
