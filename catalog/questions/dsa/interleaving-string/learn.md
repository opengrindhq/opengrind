## Pattern

Use up two strings one letter at a time, where each letter of a third string comes from one or the other. Keep one answer for each pair of counts used (dynamic programming over prefix lengths).

## Key insight

Only how many letters of s1 and of s2 are used matters, not the order they were taken in. So each pair of counts is worked out once, from two earlier ones: one letter fewer from s1, or one letter fewer from s2.

## Questions that lead there

1. Show `question`. Where can the first letter of s3 come from? And the next one?
2. What if both strings offer the letter you need? Show `greedy`, then step through it. What should the rule have done?
3. If you can't tell which string to use, what can you do? Show `every-choice`, then step through it.
4. Why does the box where neither letter fits come up twice? Is its answer different the second time?
5. What do you need to know about the letters already taken, their order or only their counts?
6. How many different pairs of counts are there?
7. The last letter came from s1 or from s2. For each one, what must already be true about the letters before it?
8. Show `table`, then step through it. Find a cell where the letter fits but the answer is still false. Why?
9. What do the top row and the first column mean?
10. Which cells does one cell read? Show `one-row`, then step through it. Why must a box be read before it is written?

## Traps

- **Taking from s1 whenever it fits.** Ask: "Both strings offer this letter. What will s2 need later?" Let them run `greedy-trap`.
- **Checking only that the letters match.** Ask: "Must the letters inside s2 keep their order?" Let them run `letters-only-trap`.
- **Skipping the length check.** Ask: "What must the lengths of s1 and s2 add up to?" Let them run `only-s3`.

## Prerequisites

- Recursion, and the idea of a smaller version of the same question.
- Nested loops over two counts.
- A table where each cell is worked out from earlier cells.
