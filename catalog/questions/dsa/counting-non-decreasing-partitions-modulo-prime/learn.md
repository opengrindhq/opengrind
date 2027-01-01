## Pattern

Dynamic programming over two numbers, the total and the group count. Sort the lists into two kinds, and turn each kind into a smaller count.

## Key insight

Look at the smallest group. If it is 1, remove it: one item and one group fewer. If it is bigger, take one item from each group: the same number of groups and `groups` items fewer. Every list is exactly one of these, so the count is the sum of two smaller counts.

## Questions that lead there

1. Show `question`. Why is 3, 2, 1 not in the row of lists?
2. How would you count the lists with no cleverness at all? Once the other sizes are picked, what must the last one be?
3. Show `every-list`, then step through it. After picking a size of 2 for the first group, why is 1 no longer allowed?
4. Why can't the first of three groups be 3 here?
5. How does this method's work grow with the answer?
6. Write out the ways to split 6 into 2 groups. Show `two-kinds`, the three ways only. Which one could lose a whole group and use up just one item?
7. Show the next stage. What smaller split is left?
8. In the other two, no group is 1. What can every group lose and still not be empty? Show the last stage.
9. Could a list be both kinds, or neither?
10. So how do you write the count for 6 in 2 as a sum of two smaller counts?
11. Show `fill`, then step through it. Before each step, ask which two cells will be read.
12. Why does the cell for no items in no groups hold 1?

## Traps

- **Counting every order.** Ask whether 3, 5 and 5, 3 are both allowed. Let them run `eight-two`.
- **Letting groups be empty.** Ask how many groups the list 2 uses when two are wanted. Let them run `two-two`.
- **Making each group strictly bigger.** Ask whether two groups can have the same size. Let them run `example-1`.
- **Starting the table with all 0s.** Ask what the first cell would be built from. Let them run `one-one`.
- **Skipping the modulo.** Ask how many digits the count can have for 1,000 items. Let them run `big-fixed`.

## Prerequisites

- Recursion, and what each call keeps for itself.
- A grid of values filled row by row.
- The remainder after a division, and why it can be taken after each addition.
