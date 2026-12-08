## Match and remove

For each value in the first list, look for a copy of it in the second list. If one is there, take that copy out and record the match. Each removal uses up one copy, so every match is counted once per copy. The search is a full scan each time, so the cost is O(n × m) time and O(m) space. With at most 1000 values per list this still runs well inside the limit.

## Count and spend

Tally how many times each value appears in the first list. Then walk the second list. When a value has a tally above zero, record it and take one off the tally. Each list is read once, so the cost is O(n + m) time and O(n) space for the tallies.

Walk the first example, `nums1 = [2, 6, 6, 1, 3]` and `nums2 = [6, 1, 6, 9]`:

| Step | Value | Tally before | Action | Result so far |
|---|---|---|---|---|
| Build | from nums1 | 2→1, 6→2, 1→1, 3→1 | | |
| 1 | 6 | 2 | record, tally becomes 1 | [6] |
| 2 | 1 | 1 | record, tally becomes 0 | [6, 1] |
| 3 | 6 | 1 | record, tally becomes 0 | [6, 1, 6] |
| 4 | 9 | 0 | skip | [6, 1, 6] |

The answer is `[6, 1, 6]`, which holds two 6s and one 1. The order can differ from the list, and the problem allows that.

Sorting both lists and walking them side by side also works, at O(n log n) time. It is slower than the tally and gives no gain here.
