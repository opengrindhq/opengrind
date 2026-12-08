## Scan the other list for each value

Take each value of `nums1` in turn. If it is not in `nums2`, and it has not been kept already, keep it. Do the same for `nums2` against `nums1`. This is correct. The cost is in the checks: each "is this value in the other list?" question scans the whole other list. With lists of 1,000 values, that is about a million comparisons per list, so the time is O(n × m), and the answers take O(n + m) space.

## Build a hash set from each list

A hash set holds each value once and answers "is this value here?" in about one step. Put `nums1` into a set and `nums2` into another. Repeats disappear on the way in, so each value is considered once. Then keep the values of the first set that the second set lacks, and do the same with the sets swapped.

Each list is read once to build its set, and each value of each set is checked once. The time is O(n + m), and the space is O(n + m) for the sets.

Walk through `nums1 = [5, 1, 9]` and `nums2 = [9, 2]`:

| Value | In `nums1` | In `nums2` | Goes into |
|---|---|---|---|
| 5 | yes | no | first answer |
| 1 | yes | no | first answer |
| 9 | yes | yes | neither |
| 2 | no | yes | second answer |

The answer is `[[5, 1], [2]]`. The order inside each list does not matter.
