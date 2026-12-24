## Pattern

Counting combinations: settle the coins in a fixed order, and fill a table with one row of counts for each coin. This is the unbounded knapsack.

## Key insight

Finish with one coin before the next one starts. A coin that is behind us never comes back, so every combination is built in one order only, and counted once.

## Questions that lead there

1. Show `question`. Write out the combinations for a small amount by hand. How do you make sure 1 + 2 and 2 + 1 aren't both on your list?
2. Take the coins in a fixed order. What are your two choices at each coin?
3. Show `choices` and step through it. Which choices lead to each green circle? Why can't 2 + 1 show up beside 1 + 2? Which question is asked twice?
4. What two things does an answer depend on? Show `memo` and step through it. Why is it safe to read the orange box from the grid?
5. How many different questions are there for `n` coins?
6. Which boxes does each box need, so in what order can we fill them? Show `rows` and step through it. Why does the arrow start in the same row?
7. Can one row do the job? Show `one-row` and step through it. Why left to right? What does a box mean once the first coin is finished?
8. What if we swap the loops? Show `orders` and step through it. Which coins were counted twice?

## Traps

- **Amounts in the outer loop.** That counts every order. Ask whether 1 + 2 and 2 + 1 are different. Let them run `permutation-trap`.
- **Returning the fewest coins.** That is a different question. Let them run `fewest-vs-count`.
- **Zero ways to pay nothing.** Using no coins is one combination. Let them run `amount-zero`.
- **Going from the largest amount down.** Each coin is then used at most once. Let them run `reuse-one-coin`.

## Prerequisites

- Recursion with a memo, and turning it into a table.
- The difference between a combination and an ordering.
