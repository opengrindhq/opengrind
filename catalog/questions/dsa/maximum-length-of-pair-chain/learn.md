## Pattern

A greedy pick that is safe by an exchange argument: finish the earliest-ending choice first.

## Key insight

Two pairs that can both be in a chain are ordered by their numbers: the first one ends before the second starts. Among the pairs that can come next, the one that ends first never blocks a better choice, so you can take it and move on.

## Questions that lead there

1. Write the check-every-set idea out loud. How many sets is that for 1000 pairs?
2. Take the first pair of a chain. Which one leaves the most room after it?
3. Two pairs overlap. Can both be in one chain? Which one would you rather keep?
4. Why does the pair that ends earlier never do worse than one that ends later?
5. So what order should you look at the pairs in?
6. When you take a pair, what number do you have to remember?

## Traps

- **Taking pairs in order of their left number.** Ask what happens when a long pair starts first. Let them run `long-first`.
- **Allowing touching ends.** Ask whether a pair can start on the same number the last one ends on. Let them run `touching-ends`.

## Prerequisites

- Sorting a list by a key.
- Saying why a greedy step is safe, at least informally (an exchange argument).
