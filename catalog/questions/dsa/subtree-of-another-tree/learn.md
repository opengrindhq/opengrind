## Pattern

Try every node of the big tree as a start. From each start, compare the two trees pair by pair, and stop at the first pair that differs.

## Key insight

Every copy has a top, and that top is some node of `root`, so trying every node as a start misses nothing. From a start, a pair is a node of each tree in the same place. A pair matches when both places are empty, or both hold the same value. An empty place against a node is a difference in shape.

## Questions that lead there

1. Show `question`. The value 6 is in both trees. Is the 6 in `root`, with everything below it, a copy of `sub_root`? What differs?
2. Where in `root` could a copy begin? Which nodes must you try as its top?
3. From one start, what must agree besides the top value? How do you find "the same place" in two trees?
4. One tree has a node in a place and the other has nothing. Is that a match?
5. How could a list of pairs still to check walk every place, empty ones included? Show `pairs`, then step through it.
6. Why does start 6 fail even though its top matched? Why is start 4 dropped after one pair?
7. Why can the walk stop at the first pair that differs, and why can it never miss a copy? What goes wrong if a pair of an empty place and a node is skipped? Show `missing-child`, then step through it.
8. How many pairs can one start check, and how many starts are there? What does that cost, and how much do the two lists hold?

## Traps

- **Matching values only.** Ask whether the children below a matching top must match too. Let them run `values-only-trap`.
- **Treating a missing child as a match.** Ask what the pair is when one tree has a child and the other has none. Let them run `missing-child-trap`.
- **Trying only the top node.** Ask where a copy could sit if not at the top. Let them run `inner-balanced`.

## Prerequisites

- Binary trees: nodes, left and right children, and missing children.
- A stack: a list where the last item added is the first taken off.
- Walking two trees together, one pair of places at a time.
