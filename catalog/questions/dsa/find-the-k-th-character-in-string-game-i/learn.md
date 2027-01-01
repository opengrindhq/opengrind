## Pattern

Following one item back through repeated doubling, then reading the same path from the binary digits of its index.

## Key insight

A letter in the second half is the shifted copy of the letter half a word earlier. The operations that copied our letter are the 1 bits of `k - 1`, so counting them gives the shifts.

## Questions that lead there

1. Show `question`. What does the word look like after the second operation?
2. How would you find the letter with no cleverness at all? Show `build-word`, then step through it.
3. How long is the word each time, and how many of its letters do we use?
4. Take one orange letter. Which blue letter did it come from, and how far back is it?
5. What about a letter in the blue half: what did this operation do to it?
6. So can you find letter 6 without the rest of the word? Show `walk-back`, then step through it.
7. Where does the walk always end, and what letter is there?
8. Which jumps did the walk make from place 5? What do they add up to?
9. Write 5 in binary. What do its digits say about each operation? Show `read-digits`, then step through it.
10. Why do we use `k - 1` and not `k`?

## Traps

- **Counting the bits of k, not of k - 1.** Ask: "The first letter needs no shifts. What does your count give for it?" Let them run `trap-k3`.
- **One shift for every operation.** Ask which letters an operation changes, and which stay. Let them run `trap-k3`.
- **Missing the first letter of the second half.** It sits at place half itself, so the test is at least half, not more than half. Let them run `example-2`, which then gives the letter a.
- **Reading place k in the built word.** Places count from 0. Let them run `example-2`, where the word has no place 2.

## Prerequisites

- Reading and building strings, and moving a letter along the alphabet.
- Writing a small number in binary.
