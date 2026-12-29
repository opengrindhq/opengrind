## Pattern

A running sum from the left, with the sum on the right taken from the total by subtracting.

## Key insight

The part from index i to the end is the total minus the sum before i. So each index needs one new number, not the whole array.

## Questions that lead there

1. Show `question`. Which element is in both parts?
2. How would you find the answer straight from the definition? Show `both-parts`, then step through it.
3. Look at the grid. How many numbers does each index read? How many additions is that for 5,000 elements?
4. When i moves one to the right, what changes in the first part?
5. Suppose you know the sum of the whole array, and the sum before i. What is the second part?
6. Show `running`, then step through it. At each step, ask for the second part before you show it.
7. Why must the second part be taken before element i joins the running sum? Show `skipped-element`.
8. Compare each special sum with the total. What is the difference at each index?
9. So which index always wins? Can you find the answer without working out either part?

## Traps

- **Counting element i once.** The second part starts at i, not after it. Ask what the slip gives at every index. Let them run `all-equal`.
- **Adding element i before subtracting.** The total minus the sum through i leaves element i out. Let them run `example-3`, where one element must count twice.
- **Starting the smallest result at 0.** Every special sum can be above 0, and then 0 is returned. Let them run `example-1`.
- **Trusting the ends.** The smallest special sum can be at any index. Let them run `min-inside` with a version that checks only the first and last index.

## Prerequisites

- Arrays and a single pass over them.
- Keeping the smallest value seen so far.
- Adding and subtracting negative numbers.
