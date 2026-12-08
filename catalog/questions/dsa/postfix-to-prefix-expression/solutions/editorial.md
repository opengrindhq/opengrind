## Join strings on a stack

Read the expression left to right and keep a stack of finished prefix strings. A letter pushes itself. An operator pops two strings, the right one first, and pushes the operator followed by the left string and then the right string. The last string left is the answer.

This is easy to check, but each join copies whole pieces, and a long chain copies the same letters again and again. The worst case is O(n^2) time with O(n) space.

## Link operators to operands, then print in prefix order

Read the expression again from left to right, keeping a stack of positions instead of strings. A letter pushes its position. An operator pops two positions, the right operand first, and records them as its children. Then it pushes its own position. When one position is left, it is the root.

Prefix order is the operator first, then the whole left part, then the whole right part. So a walk that visits a node, then its left child, then its right child, prints the answer. Use an explicit stack for that walk, pushing the right child before the left one. Every position is handled a fixed number of times, so this is O(n) time and O(n) space.

## Walkthrough on ab+c*

Positions: 0 is a, 1 is b, 2 is +, 3 is c, 4 is *.

- The letters a and b push positions 0 and 1.
- The plus at position 2 pops 1 as its right operand and 0 as its left. It pushes 2.
- The letter c pushes position 3.
- The star at position 4 pops 3 as its right operand and 2 as its left. It pushes 4, the root.
- The walk starts at 4 and prints *. Then it goes into the left child, 2, which prints +, a and b. Last comes c.

The answer is *+abc, which is (a + b) times c written in prefix form.
