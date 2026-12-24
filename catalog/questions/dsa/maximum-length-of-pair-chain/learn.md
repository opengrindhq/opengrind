## Pattern

Greedy on pairs sorted by right number. Decide each pair once, comparing it with the last one taken.

## Key insight

When pairs overlap, take the one that ends first. Whatever fits after a later end also fits after an earlier end, so this choice never makes the chain shorter.

## Questions that lead there

1. Show `question`. Which of these pairs can't be in one chain together?
2. How would you find the longest chain with no cleverness at all? Show `every-set`, then step through it.
3. In that picture, why can't the second pair follow the first? How many sets would 1000 pairs make?
4. Pick one pair to be the last in a chain. Which pairs could come just before it?
5. How do you get the longest chain that ends with it? Show `chain`, then step through it.
6. Show `room` at its first stage. A chain can hold only one of these three. Which would you take, and why?
7. Now show the room each one leaves. Does it matter where a taken pair started?
8. Which later pair fits after 3 but not after 5 or 9? Show the last stage.
9. So in which order would you look at the pairs? What do you need to remember about the ones you took? Show `walk`, then step through it.
10. A pair ends later than the last taken one, and starts before that one ends. Why must the two overlap?
11. What if you took the pairs in order of left number instead? Show `by-left`, then step through it.

## Traps

- **Taking pairs in order of left number.** Ask how much of the line a long pair closes when it starts first. Let them run `long-first`.
- **Allowing touching ends.** Ask whether a pair can start on the same number the last one ends on. Let them run `touching-ends`.
- **Building the chain in the order the pairs are given.** Ask whether the list has to be used in its own order. Let them run `falling-steps`.
- **Moving the last end after skipping a pair.** Ask which pair is still in the way. Only a taken one closes the line. Let them run `example-4`.

## Prerequisites

- Sorting a list of pairs by one of the two numbers.
- Telling whether two pairs overlap.
- Saying why a greedy step is safe, at least informally.
