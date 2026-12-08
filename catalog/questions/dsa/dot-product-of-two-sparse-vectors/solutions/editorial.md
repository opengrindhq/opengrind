## Keep the nonzero entries with their positions

The constructor walks the vector once and records each nonzero value with its position. Zeros are not stored, because a zero adds nothing to a sum.

To take a dot product, go through the stored pairs. For each one, multiply its value by the entry of the other vector at its position, and add the results. The other vector is given in full, so the lookup is a plain index.

On the first example, `nums = [1, 0, 0, 2, 3]` stores `(0, 1), (3, 2), (4, 3)`. Against `vec = [0, 3, 5, 0, 4]`, the products are `1 times 0`, `2 times 0` and `3 times 4`. The sum is 12.

Each dot product costs O(k), where k is the number of nonzero entries. Building the object costs O(n) once, and the stored space is O(k).

The approach keeps positions on purpose. Keeping only the values would pair them with the wrong entries whenever the two vectors are nonzero in different places.
