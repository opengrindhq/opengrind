## Scan the values in order

The sequence is fixed, so start at N = 0 and compute each value `3 * N + 2`. Keep the value unless it is a multiple of 4. Stop as soon as `x` values are kept. The check is on the value, not on N.

A quick way to see the spacing: out of every four consecutive values of N, exactly one value is a multiple of 4, so you drop about one term in four.

Walking `x = 6`:

| N | Value | Multiple of 4? | Kept so far |
|---|---|---|---|
| 0 | 2 | no | 2 |
| 1 | 5 | no | 2, 5 |
| 2 | 8 | yes, skip | 2, 5 |
| 3 | 11 | no | 2, 5, 11 |
| 4 | 14 | no | 2, 5, 11, 14 |
| 5 | 17 | no | 2, 5, 11, 14, 17 |
| 6 | 20 | yes, skip | 2, 5, 11, 14, 17 |
| 7 | 23 | no | six values, stop |

The loop runs until the list holds `x` values, so it visits about 4x/3 values of N. Time is O(x), since each step does constant work. Space is O(x) for the answer list.

A common slip is stopping the loop at N = x. That only looks at x values of the sequence, and after filtering you keep about three quarters of them, so the list comes back short.
