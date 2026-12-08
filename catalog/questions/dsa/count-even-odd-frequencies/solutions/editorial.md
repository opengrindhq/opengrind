## Count each value by scanning

Pick a value and count how many times it appears by scanning the whole list. Do that once per distinct value, and file the value into the odd bucket or the even bucket by its count. This is correct, but each scan is O(n) and there can be n distinct values, so the total is O(n^2) time. The seen values take O(n) space.

## Tally once, then sort by parity

Walk the list once and keep a tally for each value. Then look at each tally: an odd tally goes in the odd bucket, and an even tally goes in the even bucket. Every value sits in exactly one tally, so the buckets never overlap. The odd count is the number of odd tallies. The even count is the number of distinct values minus that.

Only the parity of each tally decides the bucket. Storing the full tally is the simplest way to get it.

Walkthrough on `[4, 4, 4, 9, 9]`:

| Value | Tally | Bucket |
|---|---|---|
| 4 | 3 | odd |
| 9 | 2 | even |

There is one odd value and one even value, so the answer is `[1, 1]`.

The tally pass is O(n) time and O(n) space, since there are at most n distinct values to store.
