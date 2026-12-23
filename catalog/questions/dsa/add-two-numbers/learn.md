## Pattern

Column addition on two linked lists: one pass over both, with a carry handed from each column to the next.

## Key insight

The lists start at the ones digit, which is where addition starts. So each column's carry is known just before the next column needs it, and one pass is enough. The pass goes on while either list has a node or a carry is left.

## Questions that lead there

1. Show `question`. Which number does each list stand for? Which digit comes first?
2. Why not turn each list into an integer and add those? What if a list has 100 digits?
3. Add 85 and 17 on paper. Which column do you start with, and what do you do when it adds up to ten or more?
4. Where on the lists is that first column? Why does this layout make the walk easy?
5. What are the things you add up in one column? What does a list add once it has ended?
6. Given a column's total, which part goes into the new node, and which part moves on?
7. Show `columns`, then step through it. Before each step, what will the total be, and what will be carried?
8. At the last step both lists have ended. Why is there still a node to write?
9. Show `carry-lost`, then step through it. What did this version forget? So when exactly may the loop stop?
10. How do you link the first digit, when the answer has no last node yet? How does a spare node in front help?
11. How many steps does the walk take for lists of m and n nodes?

## Traps

- **Dropping the last carry.** Ask what is still in hand when both lists have ended. Let them run `final-carry-trap`.
- **Losing the carry between columns.** Ask where the carry from the first column goes. Let them run `carry-chain-trap`.
- **Stopping at the shorter list.** Ask what happens to the digits left in the longer one. Let them run `uneven-trap`.
- **Returning the spare.** Ask what the first digit of the answer is if the code returns dummy. Let them run `example-1`.

## Prerequisites

- Walking a linked list node by node, and linking a new node onto its end.
- Adding on paper with a carry.
- Getting the ones digit and the tens digit of a number with division and remainder.
