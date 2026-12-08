## Place each value in the first row that has room

Go through the list in order. For each value, look at the rows from the top. Put the value in the first row that does not already hold it. If every row holds it, open a new row and put the value there.

This always gives a valid answer, since no row ever holds a value twice. It is also a fair choice for a list of at most 200 elements. Each value is compared against every element already placed, so time is O(n²) in the worst case, and space is the output.

## Send the k-th copy of a value to row k

The key fact: a value that appears c times must be spread over at least c rows, because a row holds one copy at most. So the number of rows can never be less than the largest count. It is also always enough, if the copies of each value go into rows 0, 1, 2 and so on, in order.

Keep a count of the copies of each value placed so far. For each element, its row is the count for its value. If that row does not exist yet, open it. Then add the element and bump the count.

Walk through [3, 1, 1, 2]:

- 3 has no copies placed, so it goes in row 0: [3].
- 1 has no copies placed, so it goes in row 0: [3, 1].
- The second 1 has one copy placed, so it goes in row 1, which is opened: [1].
- 2 has no copies placed, so it goes in row 0: [3, 1, 2].

The answer has two rows, since 1 appears twice.

Time is O(n), and space is O(n) for the counts and the rows.
