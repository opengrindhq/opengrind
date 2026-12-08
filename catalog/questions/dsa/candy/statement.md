A row of children stands in a line, and each child has a rating, given as an integer array `ratings`. You want to hand out candies under two rules:

- Every child gets at least one candy.
- A child with a higher rating than a neighbor, the child directly on its left or right, gets more candies than that neighbor.

Children with equal ratings have no rule between them. Return the fewest candies you need to hand out in total.

## Constraints

- The row has between 1 and 2 * 10^4 children.
- Each rating is between 0 and 2 * 10^4, inclusive.
