## Pattern

Counting by group: put equal elements together, count the choices inside each group, then add the groups.

## Key insight

Each copy of a value is either left out or kept, so every copy doubles the number of choices. One choice keeps nothing and does not count. A subsequence of equal elements holds one value only, so the values' counts add.

## Questions that lead there

1. Show `question`. Which subsequences use only the 1s? List them by position.
2. How many subsequences would you have to look at to check them all, with 40 elements?
3. Take only the three 2s. For one copy, what can you do with it? Show `each-copy-doubles`, then step through it.
4. When one more copy arrives, what happens to the number of choices, and why?
5. Which box at the bottom of the tree must not be counted?
6. Can one subsequence belong to two values? So how do the values' counts combine?
7. How would you find how many copies each value has, using no extra memory? Show `scan-each-value`, then step through it.
8. What does that scan read again and again? What could you keep instead? Show `count-copies`.
9. Show `choices-to-total`, then step through it. How many times does the doubling run in all?

## Traps

- **Counting elements, not subsequences.** Ask: "How many subsequences does a pair of equal elements make?" Let them run `two-equal`.
- **Stopping at pairs.** Ask: "What if a value has three copies and you keep them all?" Let them run `triple-trap`.
- **Leaving the empty choice in.** Ask: "What is the answer for one element?" Let them run `single-element`.
- **Forgetting the modulo.** Ask: "How big is the count when every element is equal?" Let them run `full-equal`.

## Prerequisites

- Lists, and a single pass over them.
- A map from a key to a count.
- Taking a remainder after each step of a sum or a product.
