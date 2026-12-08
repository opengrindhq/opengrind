You are given three lists of the same length that describe products. Product `i` is in category `categories[i]`, has the name `names[i]`, and costs `prices[i]`.

Return one row for each category. A row is a list of three strings: the category, the name of its most expensive product, and that product's price written as plain digits.

Rows come in the order in which each category first appears in `categories`. If a category has several products at its top price, use the one that comes first in the lists.

## Constraints

- `1 <= categories.length <= 10^5`, and `names` and `prices` have the same length
- `0 <= prices[i] <= 10^4`
- Each category and each name is a string of at most 50 characters
