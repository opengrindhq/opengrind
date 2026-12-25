## Scan from each start

A few 1s in a row hide many substrings. Three of them hold six: three of length 1, two of length 2 and one of length 3. We have to count them all without listing them all.

First, the simple way. Pick a start and read to the right. Each `1` read ends one more substring of 1s. At the first `0`, stop, because every longer substring from this start holds that `0` too.

The picture below runs this on `s = "101110"`. The grid has a cell for every substring: row is where it starts, column is where it ends. Each step settles one row.

<figure data-figure="every-start"></figure>

The answer is 7, and it is correct because every start is tried. But look at the rows for positions 2, 3 and 4. They read the same 1s again and again. A string of 100,000 1s needs about 5 billion reads. This is O(n²) time and O(1) space, which is too slow.

## Running count of 1s ending here

Count the substrings by where they end instead of where they start. How many substrings of 1s end at one particular `1`?

They can start at that `1`, at the `1` before it, and so on, back to the start of the run. So there are exactly as many as there are 1s in a row ending here. Call that number the run.

There is no need to look back to find it. One more `1` makes the run one longer, and a `0` sets it to 0. After each character, we add the run to the total.

The picture below does this on the same string. Watch the grid: each step now settles a whole column. The green cells in it are as many as the run is long.

<figure data-figure="count-walk"></figure>

This is a single scan with a running count. The count carries all we need from the characters already read, so none is read twice.

### Why nothing is missed

Every substring ends at exactly one position, so it sits in exactly one column. Each column adds its substrings of 1s and nothing else. So none is missed and none is counted twice.

The run must drop to 0 at a `0`. Without that, `"1010101"` gives 16 instead of 4, because each new `1` carries on from the ones before the `0`.

### Counting a whole run at once

A run of `k` 1s adds `1 + 2 + ... + k`, which is `k × (k + 1) / 2`. Adding only `k` is a common slip: `"11011011"` then gives 6, and the answer is 9.

You can use the formula when a run ends, but a run may end because the string does. On `"1111111"`, code that adds only at a `0` returns 0 instead of 28. Adding the run at each character needs no such last step.

### Cost

Each character is read once with constant work, so this takes O(n) time. Only the run and the total are stored, so it takes O(1) space.

With 100,000 1s the total is 5,000,050,000 before the modulo. That is too big for a 32-bit integer, so the code keeps it in a `long long` in C++ and a `long` in Java. It takes the modulo once, at the end.
