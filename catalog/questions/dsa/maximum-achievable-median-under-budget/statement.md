There are `N` students, and `N` is odd. Student `i` (counting from 0) accepts any whole mark from `lows[i]` to `highs[i]`, both included.

Give every student a mark inside their own range so that all the marks add up to at most `budget`. Sort the marks and take the middle one: the median. Return the largest median you can reach.

It is guaranteed that the sum of `lows` is at most `budget`, so a valid set of marks always exists.

## Constraints

- `1 <= N <= 10^5`, and `N` is odd
- `1 <= lows[i] <= highs[i] <= 10^5`
- `1 <= budget <= 10^8`
