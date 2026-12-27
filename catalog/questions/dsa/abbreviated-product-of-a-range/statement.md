You are given two integers `left` and `right`, with `left <= right`. Multiply every integer from `left` to `right`, inclusive, to get a product.

The product can be very large, so write it in a short form:

1. Remove all trailing zeros from the product. Let `c` be how many were removed.
2. Let `d` be the number of digits left. If `d` is more than 10, keep only the first five digits and the last five digits, joined by three dots, as `<first five digits>...<last five digits>`. The last five digits may start with `0`. If `d` is 10 or fewer, keep every digit.
3. Put `e` and then `c` after the digits.

Return this short form as a string.

<figure data-figure="question"></figure>

## Constraints

- `1 <= left <= right <= 10^4`
