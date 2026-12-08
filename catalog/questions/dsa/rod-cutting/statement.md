You have a rod `length` inches long. A piece `i` inches long sells for `price[i - 1]`, so `price` lists the prices for piece lengths 1 up to `length`.

You may cut the rod only at whole-inch marks, as many times as you like, including not at all. Then sell every piece you end up with. Return the highest sum of money you can collect.

## Constraints

- `1 <= length <= 1000`
- `len(price) == length`
- `1 <= price[i] <= 10^5`
