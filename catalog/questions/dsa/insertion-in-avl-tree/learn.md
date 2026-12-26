## Pattern

Insert into a binary search tree, then repair the balance on the way back up from the new leaf.

## Key insight

An insert changes heights only on the path from the root to the new leaf. The first lopsided node on the way back up is the only one that needs a repair. One lift repairs it when the value went down the outer side, and two when it went down the inner side. That part of the tree is then as tall as before the insert, so nothing above it changes.

## Questions that lead there

1. Show `question`. Where would a new value 35 go, and which nodes would it pass?
2. What does a plain search tree do with 1, 2, 3, 4 and 5? How tall is it? Then show `chain`, and step to the tree we want.
3. When one leaf is added, which nodes can get taller? Which can't?
4. Show `one-lift` at its first step. Walking back up from 6, where do the two sides first differ by two?
5. Is 6 on the outer side or the inner side of 4? What would happen if 4 moved up over 2?
6. 4 already has a left child, 3. Where can 3 go so that the search order still holds? Step to the end and check.
7. How tall is the tree now, and how tall was it before 6 came? What does that mean for a node above it?
8. Show `inner-case` at its first step. Try the same lift here. Which node is lopsided afterwards?
9. Which node could you lift first, so that the extra level is on the outer side?
10. Show `build`, then step through it. Before each step, ask whether a repair is needed, where, and with how many lifts.
11. Why store the heights? In which order must they be updated after a lift?

## Traps

- **One lift for every case.** On the inner side, one lift only moves the taller part across. Ask: "Where does the middle value go?" Let them run `zigzag-trap`, then its mirror, `zigzag-right`.
- **Never repairing.** The values are in search order, but the shape is a chain. Let them run `rising-short`.
- **Equal values.** An equal value goes right on the way down, so it counts as right when picking the case too. Let them run `all-equal`.
- **Updating the lifted node's height first.** Its height comes from the lower node's, which must be updated before it. Let them run `rising-short`, then its mirror, `falling-short`.

## Prerequisites

- Binary search tree insertion.
- The height of a subtree, and an empty one having height 0.
- A function that calls itself, and work done after the call returns.
- Level-order output of a tree, with nulls for missing children.
