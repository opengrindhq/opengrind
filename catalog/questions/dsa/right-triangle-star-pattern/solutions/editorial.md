## Build each row from its count

Row i of the triangle is i stars in a row. So the answer is one string for each i from 1 to n, each made by repeating the star character i times, collected in order from top to bottom.

Walk through n = 5. Row 1 is one star, row 2 is two, row 3 is three, row 4 is four, and row 5 is five. The loop runs five times and the list ends with five rows, the last one holding five stars. Nothing is left over, so no row is missing.

The loop runs n times, and the rows together hold about n squared over two characters. That makes the time O(n^2) and the space O(n^2) for the output. This is the best possible here, because the answer itself is that large. For n = 0 the loop never runs, and the answer is an empty list.
