## Pattern

Test each candidate pair against two rules: one about the values and one about the positions.

## Key insight

A pair counts only when both rules hold. The value rule is a plain equality test. The position rule is one remainder. With a list this short, checking each pair directly is the right size of work.

## Questions that lead there

1. What makes a pair count? List both rules.
2. Which rule is about the values, and which is about the positions?
3. What is the product of any position and position 0?
4. If the list has 100 entries, how many pairs are there to check?
5. Which kinds of pairs could you skip without checking them one by one?

## Traps

- **Forgetting the position rule.** Ask whether equal values are enough. Let them run `two-equal-no-multiple`.
- **Testing the gap instead of the product.** Ask which two numbers the rule multiplies. Let them run `gap-trap`.

## Prerequisites

- Nested loops over index pairs.
- Remainders, and why 0 is a multiple of every number.
