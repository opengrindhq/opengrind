## Check every pair

Try every two different positions in the list. Add their numbers. If the total is below the limit and bigger than the best so far, keep it. At the end, return the best total, or `-1` if none was found.

This is correct. The list holds at most 100 numbers, so there are at most about 5,000 pairs, and checking them all is fast enough. Time is O(n^2), space is O(1).

## Sort, then walk inward from both ends

Sort the numbers. Put one pointer on the smallest and one on the largest. Add the two. If the total is below the limit, it is a candidate, so record it, then move the small pointer up to try a bigger small number. If the total is at or above the limit, the large number is too big for the small one, so move the large pointer down. Stop when the pointers meet.

Why this is right: when a total is at or above the limit, the large number cannot pair with anything at or above the small number's position and still fit, so it can be dropped. When a total is below the limit, the small number paired with the current large number is the best for that small number, so moving the small pointer up is the only thing left to try. Time is O(n log n), dominated by the sort. Space is O(1) beyond the sort.

Walkthrough with example 3: `nums` is `[1, 7, 3, 7, 2]` and the limit is 9. Sorted, it is `[1, 2, 3, 7, 7]`. The pointers start at 1 and 7, a total of 8. That is below 9, so 8 is recorded, and the small pointer moves to 2. The pair 2 and 7 gives 9, which is not below 9, so the large pointer moves down to 3. The pair 2 and 3 gives 5, which is below 9 but smaller than 8. The pointers meet, and the answer is 8.
