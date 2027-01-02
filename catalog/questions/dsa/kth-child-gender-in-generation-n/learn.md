## Pattern

Climbing from one member of a tree to the root, in place of filling in every generation. Each step reads and removes the last binary digit of an index.

## Key insight

A first child has the same flag as its parent, and a second child is a flip. So only the number of flips on the way up to the root matters: even gives true, odd gives false. Count positions from zero and each flip is a 1 bit of the index.

## Questions that lead there

1. Show `question`. Write out generation 3. What is at position 2?
2. Put the two rules side by side. How does a first child compare with its parent? And a second child?
3. Show `all-generations`, then step through it. How many circles did we fill to read one?
4. How long is generation 50?
5. Look at the green circle in the last step. Which circles above it decide its flag?
6. Count positions from zero, and call that the index. Which indexes do the children of index 2 have? And of index `q`?
7. So how does an index tell you whether it is a second child, and where its parent is?
8. Show `climb`. We don't know the flag of the parent yet. What can we still say about the answer? Step through it.
9. Two flips on the way: what do they do together?
10. Write 5 in binary. Which digits were the flips?
11. Why may the loop stop at index 0, even when that is not the root yet?
12. Could odd or even position alone give the answer? Show `odd-position`. Why does the second pair go wrong?

## Traps

- **Answering from odd or even position alone.** Ask: "Position 3 is a first child. Whose?" Show the picture of that rule again, then let them run `n3-k3`.
- **Counting from one on the climb.** The code must start at k − 1, not k. Ask what the root gives. Let them run `example-3`.
- **Mixing up even and odd at the end.** Ask how many flips the root has. Let them run `example-3`.
- **Halving with `>>` on large numbers in JavaScript.** Ask how many bits it keeps. Let them run `deep-random`.

## Prerequisites

- A loop that makes a number smaller at each step.
- Halving with rounding down, and odd and even numbers.
- Reading a small number in binary.
