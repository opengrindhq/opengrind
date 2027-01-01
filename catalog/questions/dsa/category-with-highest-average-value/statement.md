Each row of a table has a category and a number. You are given the table as two lists of the same length: `categories[i]` is the category of row `i`, and `values[i]` is that row's number. A category can appear in any number of rows, in any order.

The average of a category is the sum of its numbers divided by how many rows it has. It doesn't have to be a whole number, and it is never rounded.

Return the category with the highest average. If several categories share the highest average, return the one that appears first in `categories`.

The picture shows the rows of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= categories.length == values.length <= 10^5`
- Each category is a non-empty string of at most 10 lowercase English letters.
- `-10^4 <= values[i] <= 10^4`
