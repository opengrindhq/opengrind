## Pattern

Two pointers that walk both lists in opposite orders, so that both have the same distance to go.

## Key insight

Walking in step fails only because one list may have more nodes before the join. If each pointer walks its own list and then the other one, both walk every node before the join and the shared part once. They reach the join on the same move. With no join, they reach the end on the same move.

## Questions that lead there

1. Show `question`. Which nodes are in both lists? What makes two nodes the same node?
2. With as much memory as you like, how would you find the first shared node? Show `remember`, then step through it.
3. In that picture both lists hold a 2. Why isn't that the answer?
4. What does the set cost, and what would we need to do without it?
5. Put a pointer at each head and move both one node at a time. Will they meet at the join? Show `in-step`, then step through it.
6. Look at the two rows in that picture. By how many moves does `b` miss `a`, and which nodes cause it?
7. What could each pointer do after the end of its list, so that both walk the same distance? Show `switch`, then step through it.
8. Count the moves each pointer makes before the join on its second lap. Why must the counts match?
9. What if the lists share nothing? What stops the loop? Show `apart`, then step through it.

## Traps

- **Comparing values.** Ask: "Can two separate nodes hold the same number?" Let them run `trap-equal-values`.
- **Walking in step without switching.** Ask what happens when one list has more nodes before the join. Let them run `trap-switch-needed`.
- **Switching one move early.** Some code switches when the next link is empty, and never stands on the end. Ask what stops the loop when nothing is shared. Let them run `single-both-separate`.

## Prerequisites

- Following a link from one node to the next.
- Telling whether two references point at the same node.
