You have a rod `length` inches long. A piece `i` inches long sells for `price[i - 1]`, so `price` holds one price for each piece length from 1 up to `length`. The prices follow no order: a longer piece can sell for less.

<figure data-figure="question"></figure>

Cut the rod at any of its whole-inch marks, as many times as you like, or not at all. Then sell every piece. Several pieces may have the same length.

Return the most money you can collect.

## Constraints

- `1 <= length <= 1000`
- `price.length == length`
- `1 <= price[i] <= 10^5`
