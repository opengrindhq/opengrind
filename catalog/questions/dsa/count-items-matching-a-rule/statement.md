Each item is a list of three strings: its type, its color and its name, in that order. A rule is made of a key and a value. The key is one of `type`, `color` or `name`, and it names the field the rule looks at. An item matches the rule when the field named by the key equals the rule's value. Items are judged on that one field only.

Return how many items match the rule.

## Constraints

- `1 <= items.length <= 10^4`
- Each item has exactly three strings, and every string has between 1 and 10 lowercase letters.
- `rule_key` is `type`, `color` or `name`.
- `rule_value` has between 1 and 10 lowercase letters.
