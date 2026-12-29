## Pattern

Count how often each value appears in each group, then combine only the best few choices from each side.

## Key insight

The other group ends on one value, so it can block only one of yours. Keep two values for each group and one of them is always free.

## Questions that lead there

1. Show `question`. What must be true of the blue positions at the end? And of the orange ones?
2. Do the two groups share any position? What does that let you work out separately?
3. A group has six positions and three already hold 20. How many changes make them all 20? Show `group-cost`, then step through it.
4. Which value is the cheapest for a group, and why?
5. In the third example, what goes wrong if each group takes its cheapest value?
6. With no cleverness at all, how would you find the best allowed pair? Show `all-pairs`, then step through it.
7. How many pairs could that be for 100,000 numbers?
8. The odd positions end on one value. How many of the even side's choices can that block?
9. So how many values does each group need to keep? Show `keep-two`, then step through it.
10. How many pairs are left? Show `four-pairs`, then step through it. Which group gave way, and why that one?
11. What should a group offer when all its numbers are the same?

## Traps

- **Not checking that the two values differ.** Both groups take their best value, and the array ends with equal neighbours. Ask what the final array looks like. Let them run `equal-pair`: the answer is 1, and this returns 0.
- **Always making the odd group give way.** The even group may lose less by moving. Let them run `limit-mixed`: the answer is 2, and this returns 3.
- **No second choice for a group of one value.** Reading a runner-up that isn't there stops with an error, and skipping it leaves no allowed pair. Let them run `four-equal`, where every number is the same.
- **Giving both groups the same size.** With an odd length, the even positions have one more. Using half the length, rounded down, for both returns 1 on `five-odd-length`, where the answer is 2.

## Prerequisites

- Counting values with a hash map.
- Even and odd indexes, and how many of each an array has.
