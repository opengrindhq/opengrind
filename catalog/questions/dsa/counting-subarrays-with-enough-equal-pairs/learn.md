## Pattern

Count the good subarrays by where they end. A sliding window finds the latest start that works for each end, and one sum counts all the earlier ones.

## Key insight

Adding numbers to a subarray never takes a pair away. So if one start works for an end, every earlier start works too. And a start that worked still works for the next end, so the left side of the window only moves right.

## Questions that lead there

1. Show `question`. How many equal pairs do three 2s make? Which subarrays hold all of them?
2. How would you count the good subarrays with no cleverness at all? Show `every-subarray`, then step through it.
3. A number joins a subarray that already holds two copies of it. How many new pairs does it make?
4. How many subarrays is that for 100,000 numbers?
5. Look at one row of the grid. Why does the green always run back to start 0?
6. So if the latest start that works is position 3, how many starts does that row add?
7. Compare each row with the one above it. Can the last green cell be further left? Why not?
8. The leftmost number leaves the window. How many pairs go with it?
9. When is it safe to drop that number, and when must it stay?
10. Show `shrink-window`, then step through it. Before each step, ask how many pairs the new number makes.
11. At position 5, three numbers leave in one step. Why is one drop not enough?

## Traps

- **Dropping only one number for each end.** Ask whether the window could still spare another number after the first drop. Let them run `counterexample-trap`.
- **Taking away the full count when a number leaves.** Ask whether a number pairs with itself. Let them run `example-2`.
- **Adding one for each end.** That counts only the shortest good subarray. Ask which earlier starts work too. Let them run `example-3`.
- **Adding starts before there are enough pairs.** While the window is short of pairs, its left end is at 0, and the sum would still add 1. Let them run `all-distinct`.
- **A total in 32 bits.** Ask how many subarrays 100,000 equal numbers have. Let them run `all-equal-large`.

## Prerequisites

- A hash map that counts how often each value appears.
- A single pass with a running total.
- Counting the positions from 0 up to `p`: there are `p + 1`.
