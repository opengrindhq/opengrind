## Pattern

Work out which orders a move can reach, and split on how many letters are in play.

## Key insight

With one letter in play, the string only rotates, so the answer is the best rotation. With two or more, the letters can be swapped into any order, so the answer is the letters sorted. The choice of k decides which case applies.

## Questions that lead there

1. With k = 1, what does each move do to the string?
2. Which strings can you reach by repeating that move?
3. With k = 2, what is different about the second letter?
4. Can a move from the second letter help you swap the first two letters?
5. If any adjacent pair can be swapped, what orders can you reach?
6. So what is the smallest string in each case?

## Traps

- **Sorting for k = 1.** Ask: "With k = 1, which strings can you reach from a string?" Let them run `rotation-trap`.
- **Rotating for every k.** Ask: "With k = 2, can a letter that is not first be moved?" Let them run `k-two-sorts`.

## Prerequisites

- String slicing and comparing strings in order.
- Reasoning about which moves are allowed at each step.
