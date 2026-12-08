## Pattern

Walk the tree one depth at a time to get one number per level. Then rank those numbers and keep only what the ranking needs.

## Key insight

The answer is a rank, not a search. Only the top `k` totals can ever be the answer, so once the totals exist, a small structure that holds the best `k` and exposes the weakest of them does all the work.

## Questions that lead there

1. How many numbers will you have once every level is totalled? Does the tree shape matter for that count?
2. If you sorted those numbers, which position is the answer?
3. Do you need every total in order, or only the top k?
4. Of the top k totals you keep, which one decides whether a new total gets in?
5. Which container hands you that one value quickly, and how do you keep it at k entries?
6. What should happen when the tree has fewer levels than k?

## Traps

- **Dropping repeats.** Ask: "Two levels total the same amount. How many places do they take?" Let them run `repeat-level-sums`.
- **Ranking from the wrong end.** Ask: "Is position k counted from the top or the bottom of the sorted list?" Let them run `largest-of-three`.
- **Reading the depth instead of the rank.** Ask: "Does k name a level or a place in the ranking?" Let them run `largest-of-three` as well.
- **Missing levels.** Ask: "What should come back when the tree is too shallow?" Let them run `too-few-levels`.

## Prerequisites

- Breadth-first walks over a binary tree, one level at a time.
- The difference between a min-heap and a max-heap, and what each one keeps on top.
- Why sums of many large values need a wide integer.
