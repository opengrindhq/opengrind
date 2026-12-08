## Pattern

Find the smallest number of steps that works, where each step only makes success more likely.

## Key insight

Adding queries never hurts, so "k queries are enough" is a yes-or-no question that flips once. Search over k, and check each k quickly by adding the covering amounts with a difference array.

## Questions that lead there

1. For one element, what decides whether it can reach zero? Is it the total, or each query alone?
2. If k queries work, do k plus one queries work?
3. Given that, how many values of k would you have to try one by one?
4. Can you test one value of k in time proportional to the array plus the queries?
5. Which way should the search move after each test?

## Traps

- **Comparing only totals.** Ask: "Does a large total help an element that no query covers?" Let them run `one-cell-short-trap`.
- **Off by one in the answer.** Ask: "If you used only the first query, how many queries did you use?" Let them run `single-cell-trap`.
- **Starting at one.** Ask: "What should the answer be if the array is already all zeros?" Let them run `already-zero`.

## Prerequisites

- Searching over a yes-or-no question that changes once.
- Difference arrays, for adding a value over a range.
- Reasoning about a single element on its own.
