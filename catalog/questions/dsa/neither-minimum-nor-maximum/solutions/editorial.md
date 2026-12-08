## Find the extremes, then scan

A number is a valid answer when it is strictly bigger than the smallest value in the list and strictly smaller than the largest. So the whole question reduces to two numbers: the smallest and the largest.

We find both in one pass over the list. Then we walk the list again and return the first number that lies strictly between them. If we reach the end without finding one, the answer is `-1`.

Take `[10, 30, 20, 40, 5]`. The smallest value is 5 and the largest is 40. Walking the list, 10 is the first number strictly between them, so 10 is returned. The statement accepts any of 10, 30 or 20, so this is correct.

Take `[3, 9]`. The smallest is 3 and the largest is 9. Neither number lies strictly between them, so the answer is `-1`.

Time is O(n): one pass for the extremes and one pass to scan. Space is O(1).

The extremes are values. Looking at the first and last positions in the list, or taking the middle entry after sorting, looks plausible but gives the wrong answer at the edges.
