## Check every arrangement

List every arrangement of the numbers 1 to n, count its inverse pairs, and count the ones with exactly k. This is correct, but there are n! arrangements, so it is hopeless past about ten numbers: O(n! · n²) time, O(n) space.

## Build each row from the row before

Let `ways[j]` be the number of arrangements of the numbers so far that have `j` inverse pairs. Add the next number at the end of an arrangement. It creates `t` new pairs, where `t` is between 0 and `size - 1`. So the new count for `j` is the sum of the old counts from `j - (size - 1)` up to `j`.

Summing that window again for every entry is O(n² · k) time. Neighbouring windows differ by one entry, so keep a running sum of the old row. Each window is then one subtraction: O(n · k) time, O(k) space.

Walk through `n = 4`, `k = 2`. The row for one number is `[1, 0, 0]`. Two numbers give `[1, 1, 0]`. Three give `[1, 2, 2]`. For four numbers, the entry for 2 is the sum of `1 + 2 + 2`, which is 5.

Keep every number modulo 1,000,000,007 as you go, so the running sums stay small.
