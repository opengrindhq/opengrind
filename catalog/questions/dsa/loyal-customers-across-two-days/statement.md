A shop keeps a log of page views for each of two days. Entry `i` of the first log says that customer `first_customers[i]` viewed page `first_pages[i]` on day one. The second log does the same for day two, with `second_customers` and `second_pages`.

Return the customers who appear in both logs and viewed at least two different pages over the two days together.

<figure data-figure="question"></figure>

A customer can view the same page more than once, on one day or on both. It still counts as one page.

List each customer once, in any order. If there are none, return an empty list.

## Constraints

- `0 <= len(first_customers) <= 10^5`, and `first_pages` has the same length.
- `0 <= len(second_customers) <= 10^5`, and `second_pages` has the same length.
- `1 <= customer id <= 10^6`
- `1 <= page number <= 10^4`
