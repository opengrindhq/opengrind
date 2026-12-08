## Sort the values by count

Count how often each value appears, using a map. Then sort the distinct values by their counts, highest first, and take the first `k`. Because the answer is unique, the first `k` in that order are exactly the ones to return.

This is simple and correct. Sorting d distinct values costs O(d log d), which is O(n log n) when most values are distinct. The statement asks for better.

## Group the values by count

The counts can never be larger than the length of the array. So make one bucket for each count from 0 to `n`, and put every distinct value into the bucket for its count. Then walk the buckets from the highest count down, collecting values until you have `k` of them.

Take `[5, 9, 5, 2, 9, 5, 7]` with `k = 2`. The counts are 5 three times, 9 twice, and 2 and 7 once each. Bucket 3 holds 5, bucket 2 holds 9, and bucket 1 holds 2 and 7. Walking down, 5 comes first, then 9, and that makes two values, so the answer is 5 and 9.

Counting takes one pass, placing the values takes one pass over the distinct values, and reading the buckets takes at most one pass over them again. The time is O(n) and the space is O(n).
