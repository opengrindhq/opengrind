## Pattern

Finding the largest value among those that occur exactly once, while ignoring every value that repeats.

## Key insight

Count how often each value occurs first. Only then choose the largest value whose count is one. A repeated value must never be the answer, even when it is the largest.

## Questions that lead there

1. In the example, which weight is the heaviest? How many loaves weigh that much?
2. Should a loaf that shares its weight with another loaf still be a candidate for the answer?
3. How would you find out how many loaves share each weight, before you choose anything?
4. Once you have those counts, which weights are left to choose from?
5. From the weights left, which one is the answer, and why that one?
6. If no weight is left, what should the answer be? What does your query give in that case?
7. Does an empty table need special treatment, or does your answer already handle it?

## Traps

- **Taking the largest weight.** They pick the heaviest loaf without checking its repeats. Ask: How many loaves weigh the heaviest amount in the example? Let them run `top-repeats`.
- **Accepting a pair.** They keep weights that occur up to twice. Ask: What does the rule say about a weight that occurs twice? Let them run `all-repeat`.
- **Returning zero for nothing.** They replace the NULL with 0. Ask: What should come back when no weight qualifies? Let them run `empty-table`.

## Prerequisites

- Grouping rows and counting each group.
- What MAX returns when there are no rows.
- Filtering groups by a condition on their count.
- Using a query inside FROM as if it were a table.
