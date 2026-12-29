You are given conversion rules as two lists of the same length. Rule `i` converts the currency `from_codes[i]` into the currency `to_codes[i]`. It works in that direction only.

<figure data-figure="question"></figure>

Return the fewest conversions that turn `source` into `target`. Each conversion uses one rule, and the next one starts from the currency it gave.

- If no chain of conversions reaches `target`, return -1.
- If `source` and `target` are the same currency, return 0.

## Constraints

- `1 <= len(from_codes) == len(to_codes) <= 10^5`
- Each currency code, including `source` and `target`, is 1 to 3 uppercase letters.
- Rules may repeat, and a rule may convert a currency to itself.
- `source` or `target` may appear in no rule.
