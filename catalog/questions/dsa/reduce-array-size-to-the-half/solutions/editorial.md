## Take the biggest groups first

Count how many times each value appears. Removing a value takes out all of its copies, so the values with the most copies clear the most room. Sort the counts from largest to smallest, and take values in that order until the removed copies reach half the array. The sort makes this O(n log n) time, with O(n) space for the counts.

## Bucket the counts

A count can't be larger than the array, so the sort isn't needed. Put each value into the bucket for its count. Then walk the buckets from the largest count down, taking values from each bucket until the removed copies reach half the array. Each bucket is visited once, so this runs in O(n) time with O(n) space.

On the first example, `arr = [9, 9, 4, 4, 4, 6, 6, 1, 1, 1]`, half is 5. The values 4 and 1 each appear three times; 9 and 6 each appear twice. Taking the values in order:

| Value taken | Copies removed | Total removed | Target reached? |
|---|---|---|---|
| 4 | 3 | 3 | no, 3 < 5 |
| 1 | 3 | 6 | yes, 6 ≥ 5 |

Two values are chosen, so the answer is 2. The four entries left are at most half of ten.
