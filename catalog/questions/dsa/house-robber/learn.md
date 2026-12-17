## Pattern

Dynamic programming along a row: take or skip each item, building on the best answers for the items before it.

## Key insight

The newest shop is either skipped or robbed. Skipped, the best total stays as it was. Robbed, its coins go on top of the best total that leaves out the shop before. So each answer needs only the two before it.

## Questions that lead there

1. Show `question`. What does robbing one shop stop you doing?
2. Would you rob the richest shop first? Show `richest-first`, then step through it. What did the first pick cost?
3. If no shop is safe to pick, what are the two choices at each one? Which shops stay open after each choice?
4. Show `choices`, then step through it. At each box, what does taking give, and what does skipping give? Which boxes ask the same question?
5. Does the answer for the open shops depend on how you got there? So how often should you work it out?
6. Now let in the shops from the left, one at a time. If you skip the newest shop, what is the best total? If you rob it, which earlier total can you add to?
7. Show `fill`, then step through it. Before each step, ask what the two arrows will bring and which one wins.
8. Which boxes are never read again? How many numbers do you really have to keep?
9. Show `totals`, then step through it. Why does the new taken total start from the old skipped one? Why can the new skipped total come from either?
10. After the last shop, which of the two totals is the answer?

## Traps

- **Robbing the richest shop first.** Ask: "What do the two shops beside it hold together?" Let them run `middle-richest`.
- **Every other shop.** Ask whether two shops in a row may both be skipped. Let them run `ends-both-win`.
- **Changing the taken total first.** The skipped total then reads the new value, and neighbours get robbed. Let them run `middle-richest` and ask how the total got so large.
- **Returning only the taken total.** Ask whether the last shop is always robbed. Let them run `example-1`.

## Prerequisites

- Recursion that tries both choices and keeps the better.
- Filling a list from left to right using earlier entries.
