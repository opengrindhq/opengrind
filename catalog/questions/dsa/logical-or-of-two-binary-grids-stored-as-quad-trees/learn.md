## Pattern

Divide and conquer on two trees at once: pair the matching quarters, work out each pair, then decide the square from its four results.

## Key insight

A leaf of 1 settles its whole square, so whatever the other tree holds there is never looked at. A leaf of 0 settles nothing by itself. And once the four results of a square are in, they alone say whether it is one leaf.

## Questions that lead there

1. Show `question`. Which cell of the first grid does each leaf stand for? What does an empty circle stand for?
2. How would you solve it if both grids were written out as cells? Show `rebuild`, then step through it.
3. Which cells were scanned more than once? What happens to that on a 512 by 512 grid?
4. Which parts of the two inputs does the top-left quarter of the answer depend on?
5. Suppose one side of a pair is a leaf of 1. What do you need to know about the other side? Show `pairs` and step through the first three pairs.
6. After the last pair, what do the four results say about the whole square? Show the last step.
7. Now one side is a leaf of 1 and the other is an inner node. How much work is left? Show `whole-squares` up to the grey leaves.
8. What if one side is a leaf of 0 and the other is an inner node? Can you just hand the other one back? Step through the rest.
9. When must a square stay an inner node?
10. Every pair uses up at least one node of the inputs. So what is the cost?

## Traps

- **A leaf of 1 loses to a split.** Ask what a leaf of 1 does to the same square of the other grid. Let them run `ones-leaf-beats-split`.
- **Always keeping the four results.** Ask what four results of 1 under one node should become. Let them run `collapse-to-one`.
- **Deciding from the inputs, not the results.** Ask when four results become one leaf, and whether the two inputs have to match for that. Let them run `two-by-two-cross`.
- **Handing back a leaf of 0's partner untouched.** Ask whether the other tree is always in smallest form. Let them run `nested-redundant`.

## Prerequisites

- Recursion, and trusting what a smaller call returns.
- A tree whose nodes either hold a value or have four children.
- Logical OR of two bits.
