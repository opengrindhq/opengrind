## Pattern

Two sequences are used up one letter at a time. At each point the answer depends only on how far along each sequence you are.

## Key insight

The question "can these first letters be made" depends only on how many letters of s1 and of s2 have been used. Store that answer for every such pair, and each one is found from its two neighbours.

## Questions that lead there

1. Take s3 one letter at a time. What decides where the next letter comes from?
2. Does it matter how you reached a point, or only how far along s1 and s2 you are?
3. If you know the answer for one fewer letter of s1, what do you still need to know?
4. Can you fill in answers from the start, so each one uses only earlier answers?
5. What do the first row and the first column mean?

## Traps

- **Taking a letter greedily.** Ask what happens to a letter of s2 that waits while s1 is read. Let them run `greedy-trap`.
- **Same letters.** Ask whether the order inside s1 and s2 has to survive. Let them run `letters-only-trap`.
- **Wrong length.** Ask what the lengths of s1 and s2 must add up to. Let them run `only-s3`.

## Prerequisites

- Nested loops over two indices.
- Filling a table from the start, where each cell uses earlier cells.
