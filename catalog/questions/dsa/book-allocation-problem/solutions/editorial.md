## Search over the page limit

If there are more students than books, some student would get nothing, so the answer is `-1`.

Otherwise, the answer is at least the biggest single book, because that book goes to one student. It is at most the total of all the pages, when one student reads everything. So search the page limits between those two numbers.

To test a limit, walk the books in order. Keep adding books to the current student while the running total stays within the limit. When the next book would go over, start a new student with that book. Count the students used. The limit works if the count is at most the number of students. Since each student can take fewer books than the limit allows and still be valid, a count below the given number is fine: a run can always be split further without going over the limit.

A limit that works also works for any bigger limit, so the yes answers form a run that starts at some smallest limit. Binary search finds that smallest limit, with about 30 checks for totals up to a billion.

On the first example, `pages = [12, 34, 67, 90]` with two students. The three possible splits give 191, 157 and 113 for the largest total. The best is 113, from the first three books and then the last book.

Each check is one pass over the books, so the work is O(n log P) time, where P is the total page count, and O(1) extra space.
