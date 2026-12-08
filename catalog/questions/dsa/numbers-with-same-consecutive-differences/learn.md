## Pattern

Build candidates one step at a time, and keep only the ones that still follow the rule.

## Key insight

The next digit depends only on the last one. From any digit there are at most two valid next digits, so the candidates form a small tree. Growing that tree level by level visits only real answers and their partial prefixes.

## Questions that lead there

1. How many numbers have n digits, and how long does it take to check each one?
2. Once you know a number's last digit, how many digits can come next?
3. What happens to a digit whose next choice falls below 0 or above 9?
4. Can a number ever start with 0?
5. When k is 0, how many different next digits are there?
6. How would you build all valid numbers of length 2 first, then extend them?

## Traps

- **Banning every zero.** Ask: "Is a zero forbidden only at the start, or everywhere?" Let them run `trap-leading-zero`.
- **Only going up.** Ask: "Does the rule allow the next digit to be smaller?" Let them run `trap-only-plus`.
- **Doubled numbers when k is 0.** Ask: "How many distinct digits are plus k and minus k when k is 0?" Let them run `trap-repeat-zeros`.

## Prerequisites

- Digits of a number and how to read them as a sequence.
- Growing a list of partial answers one step at a time.
