## Pattern

A sliding window that finds how far each start can go, then prefix sums and a binary search to answer many range queries.

## Key insight

Each start's valid ends form one unbroken stretch, and its furthest end never moves left as the start moves right. So a query splits into early starts that count in full and later starts that form a full triangle.

## Questions that lead there

1. Show `question`. With k = 1, is 110 valid? Is 1100? What decides it?
2. Take a valid substring and cut one character off an end. Can it become invalid?
3. So for one start, what do its valid ends look like?
4. The start moves right by one. Can the furthest valid end move left? Show `each-query`, then step through the first query.
5. Step through the second query. Which of this work did we already do?
6. Does a start's furthest end depend on the query? Show `reach`, then step through it.
7. A query has starts that stop before its right end, and starts that reach it. What does each early start add?
8. And what do the starts that reach it add together?
9. How do we add up many early rows without walking them? Show `answer` and step through the running totals.
10. How do we find where the early starts end? Step through the two queries.

## Traps

- **Adding whole rows for every start.** Ask: "This start reaches past the query. Should all its ends count?" Let them run `example-2`.
- **Forgetting that the first start to reach the right end may lie before the query.** Ask what happens on a string of equal characters. Let them run `all-ones`.
- **Requiring both counts to be at most k.** Ask whether 001 is valid when k is 1. Let them run `balanced-trap`.
- **Stopping once the zeros pass k, whatever the ones are.** Ask about a string of zeros only. Let them run `all-zeros`.
- **Answers that overflow.** Ask how many substrings 100,000 zeros have. Let them run `all-zeros-large`.

## Prerequisites

- A sliding window that grows on the right and shrinks on the left.
- Prefix sums: the sum of a stretch as one subtraction.
- Binary search for the first value that is at least a target.
