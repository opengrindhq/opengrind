## Pattern

Use the rule to find the few shapes an answer can take, then count the longest list of each shape in one pass.

## Key insight

If neighbouring sums are all even or all odd, every second kept number has the same parity. So a good list is all even, all odd, or switches between the two every time.

## Questions that lead there

1. Show `question`. When is the sum of two numbers even, and when is it odd?
2. Suppose you already have a good list. What must you know about it to add one more number?
3. How would that give the longest good list ending at each number? Show `ending-here`, then step through it.
4. How many pairs of numbers does that look at for 200,000 numbers?
5. Keep three numbers in a row, `a`, `b` and `c`, with both sums even. What do you know about `a` and `c`? What if both sums are odd?
6. So how many kinds of good list are there?
7. What is the longest list with only even numbers? With only odd ones?
8. For the switching kind, what can you keep from a stretch of even numbers standing together? Show `three-lists`, then step through it.
9. Why can no switching list be longer than the number of blocks?

## Traps

- **Counting only evens and odds.** Ask: "Can a good list use both kinds?" Let them run `alternating-long`.
- **Counting only the blocks.** Ask what a long stretch of even numbers is worth. Let them run `evens-win`.
- **Counting changes instead of blocks.** The first block has no change before it, so the count is one short. Let them run `decreasing-run`.

## Prerequisites

- Even and odd numbers, and the remainder when dividing by 2.
- One pass over an array with a few counters.
