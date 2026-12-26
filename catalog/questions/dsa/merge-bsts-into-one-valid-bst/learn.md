## Pattern

A hash map that finds the one piece that fits each place, followed by a single in-order walk over the joined tree.

## Key insight

No two roots are equal, so a leaf can match only one tree, and there is nothing to try. The root that matches no leaf is the top. After the trees are hung, one in-order walk checks each node against all its ancestors. Every value must be larger than the one before, and every node must be read.

## Questions that lead there

1. Show `question`. Which leaf was replaced, and by what?
2. How would you make the moves with no cleverness at all? How many looks is that for 50,000 trees?
3. What could you store so that a leaf finds its matching root in one look?
4. Can one leaf match two different trees? So how much choice is there?
5. Show `match-roots`, then step through it. Before the step that marks the top tree, ask which root is left over and what that means.
6. Every match was correct. Is the joined tree sure to be valid? Show `parent-only`, then step through it. Which two values were never compared?
7. In what order could you read the nodes so that each value should be larger than the last?
8. Show `walk-finds-it`, then step through it. Why does 5 come after everything on its left?
9. Show `walk` for a tree that passes. Why is 20 sure to be larger than 5, though they were never compared?
10. Show `two-takers`. What happens to the second leaf?
11. Show `loop-apart`. One root is left over, so what is still wrong? What could the walk count to catch it?

## Traps

- **Checking only parent and child.** Ask what a value deep on the left side must be smaller than. Let them run `ancestor-violation`.
- **Taking the first tree as the top.** Ask what changes if the list is shuffled. Let them run `tree-order-trap`.
- **Two leaves that match one root.** Ask where the second leaf goes. A version that neither counts matches nor compares the values in order fails on it. Let them run `leaf-value-twice`.
- **Trees that only match each other, beside a top tree.** Ask how many nodes the walk should read. Let them run `detached-loop`.
- **No top tree at all.** Ask which root is left over. Let them run `pointing-pair`.
- **A recursive walk on a very deep tree.** Ask how many calls are open at once on a tree 50,000 levels deep. It passes the tests here, but it could overflow the call stack elsewhere.

## Prerequisites

- Binary search trees: smaller values on the left, larger ones on the right.
- In-order traversal, and doing it with a stack.
- Hash maps that look up a value in one step.
