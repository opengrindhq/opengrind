## Pattern

Counting by group: split the array into groups of equal values, count inside each group, then add the results.

## Key insight

Inside one group of c equal elements, every non-empty set of positions is one valid subsequence, and there are 2 to the power c minus 1 of those sets. Different groups never share a subsequence, so their counts simply add. Take the modulo at every step, so the numbers stay small.

## Questions that lead there

1. If an element appears once, how many subsequences of only that value are there?
2. If it appears twice, how many are there? List them by position.
3. Does the answer for one value depend on any other value?
4. For c copies, how many sets of positions can you choose? Which of those sets is the empty one?
5. How do the answers for different values combine?

## Traps

- **Counting elements, not subsequences.** Ask how many subsequences a pair of equal values makes. Let them run `two-equal`.
- **Forgetting the sets with three or more elements.** Ask whether a value that appears three times has a subsequence of length three. Let them run `triple-trap`.
- **Counting the empty subsequence.** Ask what the answer is for one element. Let them run `single-element`.

## Prerequisites

- Hash maps, or sorting, to group equal values.
- Powers of two and modular arithmetic.
