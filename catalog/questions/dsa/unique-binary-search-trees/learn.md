## Pattern

Dynamic programming over sizes. Split on the root, multiply the counts of the two sides, and reuse the counts of smaller sizes.

## Key insight

Once the root is chosen, only the number of values on each side matters. Any left shape goes with any right shape, so one root gives the product of two smaller counts. Add those products over every root.

## Questions that lead there

1. Show `question`. Why are there two trees for two values, and why no more?
2. Take five values with 3 as the root. Which values go left, and which go right?
3. How many shapes can the left side take? And the right side?
4. How many whole trees does that make? Let them answer, then show `pairs`.
5. Would the values 4 and 5 make a different number of shapes from 1 and 2?
6. Which values do you have to try as the root? Can one tree be counted under two roots?
7. How many shapes does a side with no values have? Show `tries`, then step through it.
8. What do the two orange boxes have in common?
9. Which counts would you need before you could work out the count for 4 values?
10. So in what order would you work them out? Show `fill`, then step through it.

## Traps

- **Starting the empty side at 0.** Ask: "How many shapes does a side with no values have?" Let them run `example-2`.
- **Adding the two sides.** Ask: "Can each left shape go with each right shape?" Let them run `example-4`.
- **Forgetting that the root takes a value.** Ask: "With 4 values and 1 on the left, how many are on the right?" Let them run `example-1`.
- **Overflow in the closed form.** Ask: "How large does the running product get before you divide?" Let them run `fifteen-nodes`.

## Prerequisites

- The rule of a binary search tree: smaller on the left, larger on the right.
- Recursion, and why one call can reuse the answers of smaller calls.
- Multiplying counts for choices that do not affect each other.
