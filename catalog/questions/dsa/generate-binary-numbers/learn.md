## Pattern

Generate values in increasing order by growing them from a root, one level at a time.

## Key insight

Binary numbers form a tree. Each number x has two children, 2x and 2x+1, which are x with a 0 or a 1 added on the end. Visiting the tree level by level gives the numbers in increasing order, with no sorting needed.

## Questions that lead there

1. What is the shortest binary number, and what comes after it?
2. How many binary digits does each number in the answer have?
3. Given one number, what are the two longer numbers that start with it?
4. If you list the shortest numbers first, is the order also the order by value?
5. Which structure hands out the oldest pending item first?
6. When can you stop?

## Traps

- **Sorting the text.** Sorting the binary strings as text puts 100 before 11. Let them run `lexicographic-trap`.
- **Depth-first growth.** Following one branch to the bottom before the next gives the wrong order. Let them run `branching-trap`.
- **Never stopping.** Without a stop once values pass N, the queue never empties. Let them run `one`.

## Prerequisites

- Binary digits, and how a number gains a digit when it is doubled.
- A queue, which hands out items first in, first out.
