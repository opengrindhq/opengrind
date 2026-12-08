## Take the meeting that finishes earliest

Sort the meetings by end time. Keep the end time of the last meeting you took, starting from nothing. Walk the sorted list, and take a meeting when its start is strictly after that end time. A start equal to the end time counts as overlapping.

Why it works: the meeting that ends first leaves the most room for the rest. Any meeting you skip overlaps something you already took, and swapping it in would not free up more room. O(n log n) time for the sort, O(n) space for the sorted order.

Walkthrough on `starts = [1, 2, 4, 6]` and `ends = [3, 5, 7, 9]`:

| Meeting | Start | End | Last end so far | Taken? |
|---|---|---|---|---|
| 1 to 3 | 1 | 3 | none | yes, last end becomes 3 |
| 2 to 5 | 2 | 5 | 3 | no, 2 is not after 3 |
| 4 to 7 | 4 | 7 | 3 | yes, last end becomes 7 |
| 6 to 9 | 6 | 9 | 7 | no, 6 is not after 7 |

The answer is 2.

A brute force that tries every subset would also be correct for small lists, but it grows far too fast for 100,000 meetings.
