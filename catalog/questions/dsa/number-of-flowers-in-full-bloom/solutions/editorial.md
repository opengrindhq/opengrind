## Check every flower for every person

For each person, look at every flower and count the ones whose range covers the arrival day. A flower covers day `t` when `start <= t <= end`. This is correct, and it is simple. But with 50,000 flowers and 50,000 people it is 2.5 billion checks, far too many. The time is O(n · m) and the extra space is O(1) beyond the answer.

## Count starts and ends in sorted lists

Sort the start days and the end days separately. For a day `t`:

- The number of starts at or before `t` is the flowers that have begun.
- The number of ends before `t` is the flowers that are already over.

Every flower that is over has also begun, so the flowers in bloom are the first count minus the second. Each count is one search in a sorted list, so each person is answered in logarithmic time after one sort. The time is O((n + m) log n) and the space is O(n).

On the first example, `flowers = [[1, 4], [2, 2], [6, 9]]`, the starts sorted are `1, 2, 6` and the ends sorted are `2, 4, 9`. For day 4, there are 2 starts at or before 4, and 1 end before 4 (the end 2). So 2 − 1 = 1, and only `[1, 4]` is in bloom. For day 5, there are 2 starts at or before 5 and 2 ends before 5, so the answer is 0. The full answer is `[1, 2, 1, 0, 1]`.
