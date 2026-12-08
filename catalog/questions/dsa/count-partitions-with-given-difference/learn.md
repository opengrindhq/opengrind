## Pattern

Turn the question into a single fixed sum, then count the subsets that reach it with a table of ways for each total.

## Key insight

The two groups add up to the total, and their difference is given. Adding the two facts fixes the first group's sum at (total + difference) / 2. Once that is known, the problem is counting subsets of one sum, which the same table handles as before.

## Questions that lead there

1. If the first group sums to `S1` and the second to `S2`, what is `S1 + S2`? What is `S1 - S2`?
2. Put those two facts together. What must `S1` be?
3. When is there no answer at all? Look at the parity and at the difference.
4. Once the target is fixed, what changes compared with counting subsets of a sum?
5. Why does a zero value double the count?

## Traps

- **Odd total and difference.** Ask: "Can the two sums differ by this amount if their total is odd?" Let them run `parity-trap`.
- **Counting the difference.** Ask: "Is the first group's sum the difference, or something else?" Let them run `diff-as-sum-trap`.
- **Zero values.** Ask: "Does a zero change the count, and how?" Let them run `all-zeros`.

## Prerequisites

- Arrays and loops over values.
- Simple equations with two unknowns.
- Counting subsets of a fixed sum.
