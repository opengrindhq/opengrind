## Pattern

A fixed-length window over the string written twice in a row. Each window is one possible rotation, and its cost is measured against both alternating targets.

## Key insight

Two alternating strings of the same length differ at every position. So a rotation's mismatch count against one target tells you its count against the other: the length minus that count. Keep one running count as the window moves, and at each full window take the smaller of the count and its complement.

## Questions that lead there

1. If you could only flip characters and could not rotate, how would you find the fewest flips for this string?
2. Which alternating strings of this length could the result be? How do the two of them relate to each other?
3. Rotation is free. How many different rotations does the string have, and which of them could ever matter?
4. If you compare one rotation with the alternating string that starts with 0, what does that one count tell you about the other target?
5. When the window moves one step, which character enters and which one leaves? How does the count change?
6. So how could one pass over the doubled string give every rotation's cost, and what would you keep at each step?

## Traps

- **Checking one target only.** The candidate compares each rotation with the alternating string that starts with 0 and never with the other one. Ask: what does an already alternating string that starts with 1 cost against the 0 pattern? Let them run `ten-trap`.
- **Skipping the rotation.** The candidate compares only the string as given, without using the free move. Ask: which operation costs nothing, and has this string used it? Let them run `short-zero-run`.


## Prerequisites

- Binary strings, and what it means for neighbouring characters to be equal.
- Counting mismatches between two strings of the same length.
- Moving a fixed-size window one step at a time and updating a count in constant work.
