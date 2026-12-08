Two strings `s` and `t` have the same length, and there is a spending limit `max_cost`.

Each position can be fixed by replacing the letter in `s` with the letter in `t` at that spot. The price of one fix is the absolute difference between the two character codes. The price of a block of consecutive positions is the sum of its single prices.

Report how many letters the longest affordable block holds. A block can be used only if its price is at most `max_cost`. If no single position is affordable, report 0.

## Constraints

- `1 <= s.length <= 10^5`
- `t.length == s.length`
- `0 <= max_cost <= 10^6`
- `s` and `t` contain only lowercase English letters.
