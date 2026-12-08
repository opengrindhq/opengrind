## Pattern

Two sorted lists, merged in one pass.

## Key insight

Read a binary search tree from smallest to largest and you get a sorted list. Two sorted lists merge in one pass, so the trees never need a full sort.

## Questions that lead there

1. How could you get every value into one list? What does sorting that list cost?
2. Does the shape of a tree decide the order its values come out in?
3. Can you read a tree so that its values come out smallest first?
4. Once you have two sorted lists, what do you need to build the answer?
5. What should happen to the values left over when one list is used up?

## Traps

- **Joining the two lists end to end.** Each list is sorted on its own, but they overlap. Let them run `interleaved`.
- **Stopping when one list runs out.** The other list may still hold the largest values. Let them run `tail-left-over`.
- **Reading the right side first.** The walk comes out backwards for that tree. Let them run `one-big-both`.

## Prerequisites

- Binary search trees: smaller values on the left, larger on the right.
- Walking a tree with an explicit stack, without recursion.
- Merging two sorted lists with one pointer each.
