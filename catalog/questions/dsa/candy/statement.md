Some children stand in a row. `ratings[i]` is the rating of child `i`. Hand out candies so that both rules hold:

- Every child gets at least one candy.
- A child with a higher rating than a neighbor gets more candies than that neighbor. A neighbor is the child directly to the left or right.

Neighbors with equal ratings have no rule between them: they may get the same number or different numbers.

Return the smallest total number of candies.

<figure data-figure="question"></figure>

## Constraints

- The row has between 1 and 2 * 10^4 children.
- Each rating is an integer between 0 and 2 * 10^4, inclusive.
