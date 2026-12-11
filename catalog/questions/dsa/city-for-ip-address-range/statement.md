A table maps blocks of IPv4 addresses to cities. Each row of `ranges` is `[start, end, city]`: every address from `start` to `end`, both ends included, belongs to `city`.

An IPv4 address is written as four numbers from `0` to `255` joined by dots, like `10.0.2.200`. Addresses are ordered by their first number, then the second, then the third, then the fourth. So `9.255.255.255` comes right before `10.0.0.0`.

Given the table and one address `ip`, return the city of the range that contains `ip`. If no range contains it, return an empty string.

The rows can come in any order. No two ranges share an address, so at most one range can contain `ip`. The same city may own more than one range.

## Constraints

- `0 <= ranges.length <= 10^5`
- Each row is `[start, end, city]`, and `start <= end` as addresses.
- No two ranges overlap. Two ranges may touch, with one starting right after the other ends.
- Every address, `ip` included, has exactly four parts. Each part is a whole number from `0` to `255`, written in plain decimal with no leading zeros. Inputs are always valid, so you don't need to check them.
- A city name is 1 to 20 characters of letters, digits and spaces, with no space at either end. Return it exactly as written.
