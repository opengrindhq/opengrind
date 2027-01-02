## Pattern

Dynamic programming over prefixes, sped up with a monotonic queue: each prefix needs the latest earlier cut that fits, and the queue keeps that one at the front.

## Key insight

The latest cut that fits gives both the smallest last block and the most blocks. A cut fits once the running total reaches its own total plus its last block. So a cut is finished when a later one is ready too, or when a newer one is ready no later.

## Questions that lead there

1. Show `question`. After any number of moves, what is each element of the final array made of?
2. So what are we really choosing? Where can the last block start?
3. Say you know the best answer for every shorter prefix. What two things about each do you need to add one more block?
4. Show `every-cut`, then step through it. Why does cut 3 not fit when the total is 8?
5. Look at the green cells. Which of the cuts that fit is always picked?
6. Why does a later start never give fewer blocks? Hint: what happens if you add a number to the last block?
7. How many cuts does this try for 100,000 numbers?
8. Cut 3 has a total of 6 and a last block of 3. What must the running total reach before a block can start there?
9. Show `ready`, then step through it. How do you read the best cut off the columns?
10. Two cuts are both under the level. Will you ever need the earlier one again?
11. Cut 2 is ready at 10, and cut 3 at 9. Is there a total at which you would pick cut 2?
12. What order are the cuts left in? Show `queue`, then step through it.
13. How many times can one cut join and leave?

## Traps

- **Cutting as soon as the block is large enough.** Ask: "In 2, 1, 3, 3, what does the last 3 have to beat?" Let them run `trap-cut-early`.
- **Taking the earliest cut with the most blocks.** Ask: "Both give as many blocks. Which leaves the smaller last block?" Let them run `trap-cut-early`.
- **Needing the next block to be larger, not at least as large.** Ask: "Can two equal elements stand side by side?" Let them run `two-equal`.
- **Never dropping from the back.** Ask: "The cut behind is ready. Who is in its way?" Let them run `typical-seven-b`.
- **32-bit sums.** Ask: "How large can the total of 100,000 numbers get?" In C++ and Java, the totals need 64 bits.

## Prerequisites

- Prefix sums: a block's sum as the difference of two running totals.
- Dynamic programming over a single list.
- A deque, a list that adds and removes at both ends.
