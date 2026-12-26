## Pattern

Search a binary search tree for the key, and keep the nearest value passed on each side.

## Key insight

A node bigger than the key is a candidate for the successor, and a smaller one is a candidate for the predecessor. Each new candidate is nearer than the last one on its side. Values below the key are nearer than any candidate, so they win when they exist.

## Questions that lead there

1. Show `question`. In sorted order, which values sit beside the key?
2. How could you list all the values in sorted order? How many nodes would that visit to find two values?
3. Start at the root instead. It is bigger than the key. Which of the two answers could it be?
4. Can anything on its right be nearer to the key? So which way do you go?
5. Show `two-candidates`, then step through it. Why does 6 replace 10 with no comparison?
6. What if the key has nodes below it? Show `below-key`, then step through it. Why does its right side lie between the key and 10?
7. Which value on the key's left side is the nearest, and how do you reach it?
8. What goes wrong if you remember only the last node you left? Show `only-the-parent`, then step through it.
9. What do you return when a side has no candidate and nothing below the key?

## Traps

- **Looking only below the key.** Ask: "If the key is a leaf, where are its neighbours?" Let them run `leaf-key-trap`.
- **Remembering only the parent.** Ask: "Can a neighbour sit above the parent?" Let them run `ancestor-trap`.
- **Taking the key's own child.** Ask: "Can something on that child's other side be nearer?" Let them run `centre-root`.

## Prerequisites

- The order of a binary search tree: smaller on the left, larger on the right.
- Walking down a tree with a loop.
