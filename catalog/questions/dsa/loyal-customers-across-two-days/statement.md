Two logs of page views are kept, one for each of two days. Entry `i` of the first log says that customer `first_customers[i]` viewed page `first_pages[i]` on day one. The second log works the same way with `second_customers` and `second_pages`. A customer can view the same page more than once.

Return the customers who appear in both logs and who viewed at least two different pages across the two logs together. Each customer appears at most once in the answer, and the order of the answer does not matter.

## Constraints

- `0 <= len(first_customers) <= 10^5`, and `first_pages` has the same length.
- `0 <= len(second_customers) <= 10^5`, and `second_pages` has the same length.
- `1 <= customer id <= 10^6`
- `1 <= page number <= 10^4`
