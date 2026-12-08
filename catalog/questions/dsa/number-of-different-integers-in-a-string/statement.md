A string `word` is made of digits and lowercase letters.

Each maximal run of consecutive digits is one integer. A letter ends the run before it, so two runs with a letter between them are two separate integers. Leading zeros don't change an integer's value: `007` and `7` are the same integer.

Return how many different integers appear in `word`. If it has no digits, the answer is 0.

## Constraints

- `1 <= word.length <= 1000`
- `word` contains only digits and lowercase English letters.
