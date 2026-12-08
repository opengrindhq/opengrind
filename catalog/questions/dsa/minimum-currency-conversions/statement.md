You are given conversion rules as two lists of the same length. Rule `i` lets you convert the currency `from_codes[i]` directly into the currency `to_codes[i]`. A rule works in one direction only.

Return the fewest conversions needed to turn the `source` currency into the `target` currency, where each conversion uses one rule. Return -1 if no chain of conversions reaches the target. If the source is already the target, return 0.

## Constraints

- `1 <= len(from_codes) == len(to_codes) <= 10^5`
- Each currency code, including `source` and `target`, is 1 to 3 uppercase letters.
- Rules may repeat, and a currency may appear in any number of rules.
