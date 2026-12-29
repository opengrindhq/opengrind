## Pattern

Counting sets that make a total, a form of dynamic programming called the 0/1 knapsack. Keep how many houses use each number of cards, and allow one more row size at a time.

## Key insight

Every house either has no row of the new size, or has it at the bottom. So the new count for a number of cards is its old count, plus the old count for that number minus the row's cost.

## Questions that lead there

1. Show `question`. How many cards does a row of 4 triangles use? Where do the flat cards come from?
2. Which row sizes could be the bottom of a house of 13 cards?
3. How would you find every house with no cleverness at all? Show `build-up`, then step through it. When is a build a dead end?
4. Can the same set of rows be stacked in two ways? So can a house be counted twice?
5. What happens to the number of builds when `n` is 500?
6. Say one house of 5 cards uses only rows of 1 and 2 triangles. A row of 3 costs 8. What do you now know about 13 cards?
7. With no rows allowed, which numbers of cards can you use up, and in how many ways?
8. Now allow one more row size. Which two old counts make each new one? Show `counts`, then step through it.
9. Can a house be in both of those counts, or in neither?
10. If you keep a single row of counts, which old count must not have changed yet?
11. So in which order do you visit the boxes? Show `down`, then step through it. Is the blue box ever an orange one?
12. What happens in the other order? Show `up`, then step through it.

## Traps

- **Using a row size twice.** Ask: "Has this row already changed the box you are reading?" Let them run `repeat-row-trap`.
- **Forgetting the flat cards.** If a row of t costs only 2t, the house of 7 cards is missed. Let them run `example-1`.
- **Forgetting "build nothing".** If the count for 0 cards starts at 0, every count stays 0. Let them run `example-3`.
- **Stopping one row size early.** A row that costs exactly n is a house by itself. Let them run `eleven-cards`.

## Prerequisites

- Arrays and nested loops.
- Recursion, for the version that builds every house.
