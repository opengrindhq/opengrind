## Pattern

Make each new value from two neighbours in the original array, and write it somewhere that doesn't disturb the elements still to be read.

## Key insight

Each new value depends only on two original neighbours. While `arr` stays unchanged, each value is one XOR, and no value depends on another new one.

## Questions that lead there

1. Show `question`. Which elements of arr decide the first new value? Which decide the second?
2. Which element did both of those use? What must still be true of it when you read it the second time?
3. What is 7 ^ 7? What is 2 ^ 9? Work them out in binary.
4. Show `in-binary`, then step through it. What does an orange column say about the two neighbours? Why does the first step have none?
5. Where should the results go, so that every element still holds its original value when you read it?
6. Show `pairs` and step through it. Which elements are read in two steps?
7. What goes in the last position, and why?
8. Suppose you may use only the one array. Show `from-the-right` and step to its second step. Which value did the code read, and which should it have read?
9. Would starting from the left go wrong in the same way? Who still needs the old value at position i?

## Traps

- **Overwriting from the right.** Show the picture "Overwriting from the right goes wrong" and ask why its first step is still right. Let them run `three-small`: `[1, 2, 3]` gives `[0, 1, 3]` instead of `[3, 1, 3]`. Two elements never show the bug, as in `example-3`.
- **Forgetting the last element.** The last position never gets its value. Let them run `single`: `[42]` must give `[42]`.
- **Running the loop one position too far.** The last position has no neighbour after it. In Python, `single` already stops with an index error.

## Prerequisites

- Bitwise XOR, and reading a small number in binary.
- Reading and writing an array by position in one loop.
