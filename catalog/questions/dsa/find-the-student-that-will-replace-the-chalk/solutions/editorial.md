## Follow the class one trip at a time

Walk the students in order, starting from student 0, and take each student's chalk from the stock. When a student needs more than is left, that student is the answer. When the last student has had a turn, start again from student 0.

This is correct, because the rule is simple to follow. But each trip around the class takes `n` steps, and the class can go round many times. If `k` is a billion and one trip uses only a few pieces, there are hundreds of millions of steps. The time is O(n · (1 + k / S)), where S is the chalk one full trip uses, and the space is O(1). It is a good first method to write and say aloud, then ask how to skip the trips.

## Remove the full trips, then scan once

One full trip uses `S` pieces, whatever the starting point. So taking `k` modulo `S` removes all the full trips at once. What is left is less than `S`, and the answer depends only on that amount. Walk the students once with it, and the first one who needs more than is left is the answer. Such a student always exists, because the amount left is less than the total.

Take the example `chalk = [4, 2, 6]` and `k = 9`. One trip uses 12, so `9 mod 12` is 9.

| Student | Needs | Left before | Enough? | Left after |
|---|---|---|---|---|
| 0 | 4 | 9 | yes | 5 |
| 1 | 2 | 5 | yes | 3 |
| 2 | 6 | 3 | no | replaces |

The answer is student 2. The time is O(n) and the space is O(1). The total chalk in one trip can pass the range of a 32-bit integer, so that total should be kept in a wider type.

## Not enough

Taking away only one trip misses every case where the chalk lasts for two or more full trips. Picking a student who has exactly enough chalk is an off-by-one: that student still has what they need, and the next student is the one who runs short.
