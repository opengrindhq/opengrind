## Peel the digits off one at a time

Read the number from its units place upward. Each step gives one digit, which is `n % 10`. Multiply that digit into a running product and add it into a running sum. Then drop the digit with `n //= 10` and repeat until nothing is left. Return the product minus the sum.

The product starts at 1, not 0. A product that starts at 0 stays 0 for every number, so every answer would come out as the negated sum. Starting at 1 means the first digit multiplies cleanly. Zero digits are not skipped: a zero really does make the product zero, and that is the right answer.

The loop runs once per digit. The input is at most 100,000, so there are at most six digits. The work is one step per digit, which is O(log n) time, and it keeps two numbers, so the space is O(1).

Walk through `n = 82`:

| Step | `n` before the step | Digit | Product | Sum |
|---|---|---|---|---|
| 1 | 82 | 2 | 1 × 2 = 2 | 2 |
| 2 | 8 | 8 | 2 × 8 = 16 | 10 |
| 3 | 0 | none left | 16 | 10 |

The answer is 16 - 10 = 6.
