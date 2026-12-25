## Pattern

Compare everything with one fixed item. When there are only two possible values, knowing which indices hold the same value as index 0 is enough to count both.

## Key insight

A query's result depends only on the count of ones among its four values. Swap one index, and that count stays or moves by one. Counts that are one apart never give the same result. So ask with index 0, swap it for index `i`, and ask again: equal results mean equal values.

## Questions that lead there

1. Show `question`. You can see every value here. Which indices could you return? What can your code find out?
2. Suppose you knew which indices hold the same value as index 0. How would you find the most common value from that?
3. Why is there no need to compare index 3 with index 4?
4. A query covers four values. What about those four decides the result?
5. Show `results`, then step through it. Before each step, ask which column the query moves to and what it returns there.
6. One and three ones both return 2. Why is that no problem after one swap?
7. You want to compare index 5 with index 0. Which queries do you ask? What changes when you compare index 2?
8. Show `walk`, then step through it. Before each step, ask what the two queries will return, and what that says about the index.
9. The pass is over. Which counts let you return 0, and which mean another index?
10. Show `decide`, then step through it. Ask what to return for each array before the row fills in.
11. How many queries does the whole pass make, and is that within the limit?

## Traps

- **Treating a tie as a win for index 0.** Ask what to return when exactly half the values are the same. Let them run `even-tie`, then show the second array of the picture decide.
- **Skipping indices 1 to 4.** Ask what they know about index 1 before any query. Let them run `skip-trap`, then show the picture skipped and step through it.
- **Using indices 1, 2 and 3 for every comparison.** Ask which four indices the query gets for index 2. Let them run `odd-five`: the query fails because an index repeats.

## Prerequisites

- Counting in one pass over an array.
- Counting calls as a cost, not only how long the code runs.
