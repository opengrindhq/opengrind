You are given a list of companies, numbered from 0. Each company is a list of its products' ratings, in any order. A rating is a whole number.

Products are taken in rounds. In each round, visit the companies in order, starting from company 0. Each company gives the product with the highest rating it has left. A company with no products left is skipped.

Keep going until every product has been taken. Return the ratings in the order the products were taken.

<figure data-figure="question"></figure>

A company may have no products at all, and ratings may repeat. If no company has any products, return an empty list.

## Constraints

- `1 <= companies.length <= 1000`
- `0 <= companies[i].length`
- The total number of products across all companies is at most 100,000.
- `0 <= companies[i][j] <= 10000`
