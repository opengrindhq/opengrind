A street runs east to west. Each of its two sides has `n` plots, numbered from 1 to `n`. Any plot may get one house. The rule is that on the same side, no two houses can stand on neighboring plots. The two sides follow the rule separately, so a house on plot `i` of one side does not stop a house on plot `i` of the other side.

Count every arrangement of houses across the whole street that obeys the rule. Leaving every plot empty counts as one arrangement. The count can be very large, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= n <= 10^4`
