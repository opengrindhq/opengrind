## Pattern

Split each answer into a part from the left and a part from the right. A running product carries each part along the list, one number at a time, so nothing is multiplied twice.

## Key insight

The product of everything but `nums[i]` is the product of everything before i times the product of everything after i. Each of those grows from its neighbour's by one multiplication, so one walk from each end builds them all, and one running number each is enough.

## Questions that lead there

1. Show `question`. Why can't you multiply everything once and divide? What does a zero do to that total, and what does the statement say about division?
2. Show `every-other`, then step through it. How many multiplications does one row take, and how many for 100,000 numbers?
3. Look at two rows next to each other in the grid. How much do they share, and is any of it reused?
4. Split a row at its dot. How does the left part of row i grow from the left part of row i - 1?
5. Show `two-arrays`, then step through it. Which boxes does each new box read?
6. Each `suffix` value is used once, in order from the right. Does it need an array at all? Where could the left parts live?
7. Show `two-passes`, then step through it. When pass two reaches position i, which numbers does `right` hold?
8. In one step, should `nums[i]` go into the running product before or after the answer uses it?

## Traps

- **Dividing by the total.** Ask: "What is the total once a zero is multiplied in, and what can you divide it by?" Let them run `one-zero-middle`.
- **Treating one zero as zeroing every answer.** Ask: "Which position keeps a value when there is exactly one zero?" Let them run `one-zero-middle`.
- **Counting a number in its own product.** Ask: "When answer[i] takes its right part, has nums[i] been multiplied into it yet?" Let them run `example-1`.
- **Starting pass two from the front.** Ask: "Which numbers does a running product from the front hold, and which does answer[i] still need?" Let them run `typical-mix`.

## Prerequisites

- Lists, and a walk over them from either end.
- A running value: what it holds after each step of a loop.
