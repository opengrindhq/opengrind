## Pattern

Backtracking over a sorted list, where each candidate is used at most once.

## Key insight

Sorting puts equal values side by side. At any one point in the search, equal values lead to the same answers, so only the first of them needs trying there. A later copy can still be used deeper in the same search.

## Questions that lead there

1. Pick two candidates from a list by hand, then pick them in the other order. Do you get a new set?
2. If two candidates have the same value and you use one of them, can the other still be used?
3. What is different between using the second copy of a value at the same point, and using it later?
4. Why does sorting help you stop early?
5. What happens if you let the same candidate be picked again?

## Traps

- **Skipping every repeat.** Ask: "Can the second copy of a value ever be used?" Let them run `pairs-trap`.
- **Reusing a candidate.** Ask: "Is one candidate allowed in the set twice?" Let them run `reuse-trap`.
- **Many equal candidates.** Ask how many different sets of three 1s there are. Let them run `all-ones-small`.

## Prerequisites

- Recursion with a choice at each step.
- Sorting a list and using the sorted order to stop a loop early.
