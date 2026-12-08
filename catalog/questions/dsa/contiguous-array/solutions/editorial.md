## Count every stretch

Try every start position. From each start, extend the stretch one value at a time and count the 0s and 1s. Whenever the two counts match, the stretch is a candidate, and the longest candidate is the answer.

This looks at every stretch once, so it takes O(n^2) time and O(1) extra space. At 100,000 values that is billions of steps, which is far too slow.

## Remember the first place each total appeared

Count each `1` as +1 and each `0` as -1, and keep a running total. Before the list the total is 0, at place -1. If the total at place `j` equals the total at an earlier place `i`, the values from `i + 1` to `j` cancel out, so they hold equal 0s and 1s. That stretch has length `j - i`.

For one total, the earliest place gives the longest stretch ending here. So store only the first place each total appears, and at each step measure back to it.

Walk through `[1, 1, 0, 0, 1]`. Start with total 0 at place -1.

- Place 0: value 1, total 1. First time, so store place 0.
- Place 1: value 1, total 2. First time, so store place 1.
- Place 2: value 0, total 1. Stored at place 0, so the stretch from index 1 to 2 has length 2.
- Place 3: value 0, total 0. Stored at place -1, so the stretch from index 0 to 3 has length 4.
- Place 4: value 1, total 1. Stored at place 0, so the stretch from index 1 to 4 has length 4.

The longest is 4.

This takes O(n) time and O(n) extra space for the table of totals.
