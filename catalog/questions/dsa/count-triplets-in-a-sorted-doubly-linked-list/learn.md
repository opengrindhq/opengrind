## Pattern

Fix one item, then walk two pointers toward each other over the rest of a sorted sequence.

## Key insight

With the first node fixed, add the smallest and the largest value left. If the sum is too big, the largest is too big with every partner. If it is too small, the smallest is too small with every partner. On a match both are finished, because no value repeats. So every sum finishes at least one node.

## Questions that lead there

1. Show `question`. Which triplets work here? Does their order matter?
2. How would you count them with no cleverness at all? Show `every-triplet`, then step through it. What does one sum settle?
3. How many triplets do 1,000 nodes make?
4. Fix the first node, -4. What must the other two add up to? What do you know about the nodes after it?
5. Now fix -1 and add the first and the last of the nodes after it: 0 and 9. The sum is 8, too big. Can 9 work with any other partner?
6. What would you do if the sum were too small?
7. After a match, could either of the two nodes be in another match with this first node?
8. Show `walk-in`, then step through it. At each step, which cells does one sum cross out, and why?
9. When you fix the next node, where do left and right go?
10. Can you leave a first node after one match? Show `one-match-each`, then step through it.
11. Left and right are neighbours. Do they still need a sum? Show `neighbours-skipped`, then step through it.
12. After a match on two neighbours, where are left and right? How does the code know to stop?

## Traps

- **Stopping at the first match.** Ask whether one first node can be part of two different triplets. Let them run `trap-several-pairs`.
- **Skipping two neighbours.** Ask whether left and right still need a sum when they are side by side. Let them run `three-adjacent`.
- **Missing the crossing.** Ask where left and right go after a match on two neighbours. Let them run `three-adjacent` here too.
- **Too few nodes.** Ask what left is when the first node is the tail. Let them run `one-node`.

## Prerequisites

- Walking a linked list along `next`, and back along `prev`.
- Sorted lists, and what a larger or smaller value does to a sum.
