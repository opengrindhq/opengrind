## Pattern

Backtracking on a list that must keep its order: grow a run one entry at a time, and in each place try each different value once.

## Key insight

Once a run drops, nothing added later can mend it, so a smaller entry is never taken. Two equal values make a repeat only when they are tried in the same place. The first one's branch already holds every run the later one could make there. So each place keeps its own set of tried values and skips the rest.

## Questions that lead there

1. Show `question`. Why is `[2, 3]` returned only once, and why is `[2, 1]` not there?
2. How would you find every run with no cleverness at all? Show `every-pick`, then step through it.
3. Which boxes were crossed out, and why? Which two boxes hold the same run?
4. How many picks is that for fifteen entries?
5. If a run ends in 3, which later entries can follow it? What happens to every pick that adds a 1 there?
6. Show `skip-repeats`, and step to the first crossed-out box. Why does the box after it go too?
7. Step on to the first orange cross. What was tried in that place before? Could the last 3 make a run there that the first 3 can't?
8. The last 3 was taken after `[2, 3]`, though a 3 was already in the run. What was different there?
9. Could you sort the list first, so that equal values stand together?
10. What if the code kept one set for the whole search? Show `one-set`, then step through it.

## Traps

- **Listing repeats.** Ask how many different runs three equal entries can make. Let them run `repeat-trap`.
- **Strictly increasing.** Ask whether a run may hold the same value twice in a row. Let them run `strict-trap`.
- **One set for everything.** Ask what a value tried as the second entry says about trying it as the third. Let them run `example-1`.
- **Sorting first.** Ask whether every run of the sorted list is also a run of the real one. Let them run `example-2`.
- **Comparing only with the entry before.** Equal values may stand apart in the list, so checking the neighbour misses them. Let them run `example-4`.

## Prerequisites

- Recursion that adds a value, calls itself, then takes the value back out.
- Sets for "seen before" checks.
- Every pick from a list as a take-or-leave choice for each entry.
