Each row of a table has a category and a number. You are given the table as two lists of the same length: `categories[i]` is the category of row `i`, and `values[i]` is that row's number.

For each category, find the average of the numbers in its rows. Return the category with the highest average. If several categories share the highest average, return the one that appears first in `categories`.

## Constraints

- `1 <= categories.length == values.length <= 10^5`
- Each category is a non-empty string of at most 10 lowercase English letters.
- `-10^4 <= values[i] <= 10^4`
