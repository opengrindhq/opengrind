## Sort, then compare neighbours

Sort the values and take the largest step between neighbours. This is correct, but sorting takes O(n log n) time and the statement asks for linear time.

## Split the range into equal buckets

The key fact: `n` values give `n - 1` steps, and those steps must cover the whole range from the smallest value to the largest. So the biggest step is at least `size = ceil((max - min) / (n - 1))`.

Cut the range into buckets that are `size` wide. There are at most `n` of them. Two values in the same bucket are less than `size` apart, so the biggest step never lies inside a bucket. It lies between two non-empty buckets.

So keep only each bucket's smallest and largest value. Walk the buckets in order, skip the empty ones, and compare each bucket's smallest value with the previous non-empty bucket's largest value.

Walk through example 1, `[5, 1, 4, 9, 2]`. The smallest value is 1 and the largest is 9, so `size = ceil(8 / 4) = 2`. Each value goes into bucket `(x - 1) // 2`:

| Bucket | Covers | Values | Smallest | Largest |
|---|---|---|---|---|
| 0 | 1 to 2 | 1, 2 | 1 | 2 |
| 1 | 3 to 4 | 4 | 4 | 4 |
| 2 | 5 to 6 | 5 | 5 | 5 |
| 3 | 7 to 8 | none | | |
| 4 | 9 to 10 | 9 | 9 | 9 |

Walk the non-empty buckets: `4 - 2 = 2`, then `5 - 4 = 1`, then `9 - 5 = 4`. The answer is 4.

Each value is placed once and there are at most `n` buckets, so the time is O(n) and the extra space is O(n). If every value is equal, the width would be zero, so that case returns 0 first.

Do not compare a bucket with the next bucket by index only. Bucket 3 is empty, so the step from 5 to 9 crosses it.
