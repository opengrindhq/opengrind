## Scan the array for each value

For each value in the array, count its copies by scanning the whole array. If that count equals the value, it is lucky. Keep the largest lucky value seen, or -1 if there is none.

The scan for each value repeats the same counting for every copy of it. With up to 500 values that is at most 250,000 comparisons, which is fast enough at the limits. It is O(n²) time and O(1) space.

## Tally the counts, then check each value

Count how often each value appears in one pass, and store the counts. Then go through the values. A value is lucky when its count equals the value itself. Keep the largest lucky value, and return -1 if no value qualifies.

Take `arr = [7, 4, 4, 4, 4, 1]`. The tallies are 7 → 1, 4 → 4, and 1 → 1:

| Value | Count | Count equals value? |
|---|---|---|
| 7 | 1 | no |
| 4 | 4 | yes |
| 1 | 1 | yes |

Both 4 and 1 are lucky. The largest is 4, so the answer is 4.

Counting takes one pass over the array, and the check looks at each distinct value once. That is O(n) time and O(n) space for the tallies.
