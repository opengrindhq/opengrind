You have a list of companies, numbered from 0. Each company lists some products, and each product has a rating, which is a whole number.

First, within each company, order its products from highest rating to lowest.

Then take products in rounds. In each round, visit the companies in order, from company 0 up to the last one. From each company that still has products left, take its next product. Companies with no products left are skipped. Keep going until every product has been taken.

Return the ratings of the products in the order they were taken.

## Constraints

- `1 <= companies.length <= 1000`
- `0 <= companies[i].length`, and the total number of products across all companies is at most 100000
- `0 <= rating <= 10000`
