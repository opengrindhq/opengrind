## Pattern

Walk the two sides of one tree together, one mirror pair at a time.

## Key insight

The root's two children mirror each other. When two nodes mirror each other, so do their outer children, and so do their inner children. So each pair leads to the pairs below it, with no walk back to the root. A pair stands for two nodes, so its product is added twice.

## Questions that lead there

1. Show `question`. Which moves lead from the root to the 4? So which node is its mirror?
2. What is the root's mirror, and what does the root add to the sum?
3. With no cleverness at all, how would you find the mirror of every node? Show `flipped-path`, then step through it.
4. Look at the last four products. Where have you seen them before?
5. How many moves would those walks take on a tree with two arms of 50,000 nodes?
6. Which two nodes below the root are easy to pair at once?
7. You have the 2 and the 3 as a pair. Who does the left child of the 2 go with, and why?
8. And the right child of the 2? Show `mirror-pairs`, then step through it.
9. How much does one pair add to the sum?
10. How many pairs can be waiting at the same time?

## Traps

- **Pairing left with left.** Ask which moves reach the 4, and which reach its mirror. Let them run `example-4`.
- **Adding each pair once.** Ask how many node products one pair stands for. Let them run `two-children`.
- **Squaring every value.** The first example hides this, because its mirrored values are equal. Let them run `example-2`.
- **Counting the root twice.** Ask which pair the root is in. Let them run `single-node`.
- **Forgetting the remainder.** Ask how large the sum can get. Let them run `mod-wrap`.

## Prerequisites

- Binary trees: nodes, left and right children, and missing children.
- A stack: the last item added is the first one taken.
- Taking a remainder as a sum grows, so that it stays small.
