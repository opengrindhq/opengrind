You get a list of non-negative integers, `ids`. Return a list of two integers, `[verified, total]`.

The first number, `verified`, is 1 when every pair of neighbours passes, and 0 when some pair fails. Two neighbours pass when they share at least one digit: some digit appears in both of their decimal forms. Only numbers that sit next to each other are compared, so `ids[i]` is checked against `ids[i + 1]`. A list with fewer than two numbers has no pairs to check, so `verified` is 1.

The second number, `total`, is the sum of all the numbers in the list, whether or not every pair passes. It is 0 for an empty list.

<figure data-figure="question"></figure>

## Constraints

- `0 <= ids.length <= 10^5`
- `0 <= ids[i] <= 10^9`
- The total fits in a 64-bit integer.
