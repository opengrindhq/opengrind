# Insert into a Sorted Circular Linked List

## Scan for the gap

Start at the given node and look at each value together with the value after it. Going round once is enough. The new value goes after the first pair where it fits: it is at least the first value and at most the next one. The pair that drops from the largest value back to the smallest also counts, because a value above the largest or below the smallest belongs there.

Take the circle 3, 4, 1 and the value 2. The pair 3 and 4 does not fit, since 2 is below 3. The pair 4 and 1 is the drop, but 2 is neither above 4 nor below 1. The pair 1 and 3 fits, because 2 sits between them. The new value goes after 1, and the circle reads 3, 4, 1, 2.

A circle that holds only one value always has a place, because that value is both its first and its last neighbour. An empty circle becomes a circle holding the new value.

The walk takes O(n) time, one look at each value, and O(n) space for the new circle. Once the place is found, the loop stops, so the walk never goes round twice.
