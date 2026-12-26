## Pattern

Read a tree's preorder listing once and keep one running count: the places in the tree that still wait for an item.

## Key insight

Every item fills one place, and a value also opens two for its children. A listing is valid when no item arrives with zero places waiting, and the count is exactly zero at the end.

## Questions that lead there

1. Show `question`. Which items are nodes, and what does each `#` stand for?
2. Which three items in a row tell you that a node is a leaf?
3. If you swap those three for a single `#`, does the rest of the tree change? Show `collapse`, then step through it.
4. After a leaf is cut off, which node can become a leaf next? Where does it stand in the list?
5. What does it mean when no leaf is left but the list is longer than one? Show `collapse-stuck`.
6. How many passes could a long chain need?
7. Before you read anything, how many places wait for an item? How many does a value fill, and how many does it open? What about a `#`?
8. Do you need to know where the next place is, or only how many wait? Show `fill-places`, then step through it.
9. What if an item arrives and nothing waits? Show `no-place-left`.
10. What must the count be when the string ends? Show `places-left`.

## Traps

- **Counting only how many of each.** The numbers can match while the order is wrong. Ask: "Does it matter where the empty spots sit?" Let them run `count-trap`.
- **Checking only at the end.** The count can reach zero early and come back to zero. Ask what should happen when the tree is already whole. Let them run `dip-to-zero`.
- **Starting from zero.** Ask how many places wait before the first item. Let them run `lone-null`.
- **Collapsing in a single scan.** A cut can make an earlier node a leaf. Ask which one. Let them run `chain-of-nines`.

## Prerequisites

- Splitting a string on a separator.
- Keeping a running count while reading a list once.
- A binary tree's children, and preorder order.
