A sorted circle is a ring of integers. Going round once from its smallest value, the values never go down. After the largest value, the ring comes back to the smallest.

You get such a circle as a list `circle`. `circle[0]` is the starting node, each value is followed by the next one in the list, and the last value is followed by `circle[0]`. The starting node can be anywhere in the ring, so it need not hold the smallest value.

<figure data-figure="question"></figure>

Insert the integer `insert_val` so that the circle stays sorted. If more than one place works, any of them is accepted.

Return the values of the new circle as a list, read from the same starting node. If `circle` is empty, return a list that holds only `insert_val`.

Values can repeat, and all of them can be equal.

## Constraints

- `0 <= len(circle) <= 50000`
- `-1000000 <= circle[i] <= 1000000`
- `-1000000 <= insert_val <= 1000000`
- `circle` is a sorted circle, as described above.
