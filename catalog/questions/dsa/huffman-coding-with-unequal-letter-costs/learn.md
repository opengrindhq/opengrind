## Pattern

Dynamic programming over time: walk the code tree one time unit at a time, keeping only counts.

## Key insight

Each unit of time costs the total probability of the symbols still being sent. So the cost can be added as the tree is filled, and only three counts matter.

## Questions that lead there

1. Show `question`. If one symbol's code is just A, which codes are ruled out for the others?
2. What does a set of codes look like as a tree? Where must the codes sit?
3. Once the tree is fixed, which symbol gets which code? Show `every-tree`, then step through it.
4. How fast does the number of trees grow with more symbols?
5. Show `by-unit` up to its units. What does each row add up to? What does each column add up to?
6. So what does one unit of time cost?
7. At one moment, what do you need to know about the tree to carry on? Is its whole shape needed?
8. A free position can become a code or split. When are the two children of a split free?
9. Two ways of splitting reach the same counts. Do you need to solve both? Show `fill`, then step through it.
10. What should a box cost when its positions run out and symbols are left?

## Traps

- **Using ordinary Huffman merges.** Its merges treat both letters as equal. Giving the likelier group the A isn't enough. Let them run `merge-trap`.
- **Giving the lighter group the A.** The likely symbol is stuck with the slow letter. Let them run `two-skewed`.
- **Ordering codes by length.** BB is shorter than AAA but slower. Let them run `merge-trap`.
- **Freeing both children of a split at the same time.** The B child comes a unit later. Let them run `example-1`.
- **Letting a dead end cost nothing.** Positions ran out with symbols left, so it must cost infinity. Let them run `two-equal`.
- **Forgetting to order the symbols.** Let them run `unsorted-three`.

## Prerequisites

- Binary trees, and reading a path from the root as a string.
- Recursion that remembers its answers.
