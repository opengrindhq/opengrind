A table says which city owns which IPv4 addresses. Each row of `ranges` is `[start, end, city]`: every address from `start` to `end`, both included, belongs to `city`.

An IPv4 address is written as four parts joined by dots, like `10.0.2.200`. Each part is a number from `0` to `255`. Addresses are ordered by their first part, then the second, then the third, then the fourth. So `9.255.255.255` comes right before `10.0.0.0`.

<figure data-figure="question"></figure>

Given the table and one address `ip`, return the city of the range that holds `ip`. If no range holds it, return an empty string.

The rows can come in any order. No two ranges share an address, so at most one range can hold `ip`. The same city may own more than one range.

## Constraints

- `0 <= ranges.length <= 10^5`
- Each row is `[start, end, city]`, and `start <= end` as addresses.
- No two ranges overlap. Two ranges may touch, with one starting right after the other ends.
- Every address, `ip` included, is valid, with no leading zeros in any part. You don't need to check this.
- A city name is 1 to 20 characters of letters, digits and spaces, with no space at either end. Return it exactly as written.
