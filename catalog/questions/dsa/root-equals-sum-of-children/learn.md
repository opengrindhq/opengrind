## Pattern

Read a small tree of a fixed shape, and turn the question into one comparison.

## Key insight

With exactly three nodes there is nothing to search for. Both children count, so add them first. The test is equal, so a top node that is too big is a miss, just like one that is too small.

## Questions that lead there

1. Which numbers does the answer depend on? Show `question` and let them point at the nodes.
2. Work out the answer for the first example by hand. What did you do with the two children? Show `add-and-compare`, then step through it.
3. In the second example the left child is already more than the top node. Can you stop there? Show `negative-child`, and ask what a negative right child could do.
4. What happens if you never read the right child? Show `left-short`, and stop before the right child turns orange.
5. Is a top node that is bigger than the total good enough? Show `bigger-top`, and ask what the shaded band means.
6. How much work is this, and does it depend on the numbers?

## Traps

- **The left child only.** Ask what the right child adds. Let them run `left-only-trap`: the top node holds 6 and each child holds 3.
- **At least instead of equal.** Ask whether a bigger top node is a match. Let them run `at-least-trap`: the top node holds 9 and the total is 4.
- **Subtracting instead of adding.** Ask them to read the question once more. Let them run `difference-not-sum`: the top node holds 4, and 7 minus 3 is 4, but the total is 10.

## Prerequisites

- Reading the number in a tree node, and in its left and right children.
- Adding integers when one is negative.
