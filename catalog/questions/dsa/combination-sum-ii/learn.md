## Pattern

Backtracking over a sorted list, where each candidate is used at most once and an equal value is skipped in the same place.

## Key insight

Two equal candidates clash only when they compete for the same place in a set. The first one's branch already holds every set the second could start there. So try each different value once in each place, and still allow the second copy after the first.

## Questions that lead there

1. Show `question`. The list holds three 1s. Which sets add up to 4, and how many 1s may a set use?
2. How would you build sets one pick at a time, so that no candidate is used twice?
3. When can you stop and go back? What does sorting the list first give you?
4. Show `every-set`, then step through it. Which two boxes hold the same set?
5. Compare the branch under the second 1 with the branch under the first. Is anything in it new?
6. So where should the second 1 be skipped? Where must it still be allowed?
7. How can the code tell those two cases apart? Show `skip-repeats`, then step through it.
8. What if the code skipped every value equal to the one before it? Show `skip-too-much`, then step through it.

## Traps

- **Skipping every repeat.** Ask: "The first 1 is already in the set. Is taking the second one a repeat?" Let them run `pairs-trap`.
- **Reusing a candidate.** Ask: "After you pick a candidate, where should the next search start?" Let them run `reuse-trap`.
- **Many equal candidates.** Ask how many different sets of three 1s there are, and how often the first approach builds that set. `all-ones-small` shows it: one set, built many times.
- **Forgetting to sort.** Ask: "How does the skip find an equal value that isn't next door?" Let them run `example-4`.

## Prerequisites

- Recursion with a choice at each step, undone before the next choice.
- Sorting a list, and using the order to stop a loop early.
