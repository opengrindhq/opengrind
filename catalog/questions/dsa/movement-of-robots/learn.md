## Pattern

A simulation that turns out not to need simulating, then a sum over all pairs done in one pass over a sorted list.

## Key insight

Just after a meeting, one robot leaves that spot going left and one going right, exactly as if they had walked through each other. So every robot can walk straight on. Then, with the ends in order, all distances back from `p` are `p` times the number of earlier ends, minus their sum.

## Questions that lead there

1. Show `question`. If only one robot stood on the line, where would it be after `d` seconds?
2. What makes several robots harder? Which two can meet next?
3. Show `meetings` and step to the first meeting. Which way does each robot leave that spot?
4. If they had walked through each other, what would you see there instead?
5. Step on to the end. The paths above bend and the walks below don't. What stays the same in every row?
6. Does a sum over every pair care which robot stands where?
7. So where does each straight walk end? Show `every-gap`, then step through it. How many steps would 100,000 robots take?
8. Show `whole-block` at its start. What does having the smallest end first promise about the rows above `p`?
9. If each row above were `p` squares wide, how many squares is that? Which of them are not distance?
10. Step through `whole-block`. Before each step, ask for the block and the blue count. What must we remember for the next row?

## Traps

- **Skipping the sort because the starts are in order.** Ask whether straight walks keep the robots in order. Let them run `crossing-trap`.
- **Walking every robot the same way.** Ask what the letter changes about the end. Let them run `example-3`.
- **Counting each pair twice.** Ask how many pairs two robots make. Let them run `two-same-way`.
- **Forgetting the remainder.** Ask how large the sum can get. Let them run `overflow`.
- **Taking the remainder of each end.** Ask what a negative end turns into in Python, and where it lands in the order. Let them run `no-time` there.
- **Using 32-bit integers.** Ask how large a block can get with ends in the billions. Let them run `overflow` in C++ or Java.

## Prerequisites

- Sorting a list and reading it once from left to right.
- Absolute difference as the distance between two numbers.
- Taking a remainder of a large sum.
