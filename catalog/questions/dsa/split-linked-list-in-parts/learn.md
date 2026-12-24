## Pattern

Count first, then cut. One walk over a linked list gives its length, and the length fixes every later step.

## Key insight

The sizes depend only on the length and k. Every part gets the even share, and the first parts take one leftover node each. So one count settles every cut before any link is touched.

## Questions that lead there

1. Show `question`. How many nodes does each part get here, and why does the first part get more?
2. What do you need to know about a list before you can say how big its first part is?
3. Suppose you count the nodes left before every part. Show `recount`, then step through it. Which nodes are counted again and again?
4. Go back to the first count. Six nodes, four parts: how many nodes is every part sure to get?
5. How many nodes are left over, and which parts should take them?
6. So when do you know the size of the last part? Show `cut`, then step through it until every size is known.
7. You are on the last node of a part. What must you save before you cut the link after it? Step through the cuts.
8. What happens with four parts and only three nodes? Show `short-list`, then step through it.

## Traps

- **Rounding every share up.** Ask what the last part holds after the first three are cut. Let them run `uneven-ceil-trap`.
- **Giving the leftovers to the last part.** Ask whether an earlier part may be shorter than a later one. Let them run `remainder-first`.
- **Dropping empty parts.** Ask how many parts must come back. Let them run `more-parts-than-nodes`.
- **Not cutting the link after a part.** Ask what you see if you follow the first part to its end. Let them run `exact-split`.

## Prerequisites

- Singly linked lists, and walking one node by node.
- Dividing whole numbers, with a remainder.
