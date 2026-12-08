## Pattern

Unfold a bouncing path into a straight line, then read the answer from where the line first lands on a corner.

## Key insight

The beam reaches a corner after a fixed number of room widths across and up. Each copied room flips the side the beam is on, so only the parity of those two counts decides the corner. Divide out common factors first, so the counts are the smallest ones that work.

## Questions that lead there

1. Take `p` equal to `q`. Where does the beam end up after one trip?
2. If the room is copied across each wall, what does the beam look like?
3. After how many widths across does the beam first sit on a corner?
4. How many widths up has it crossed by then?
5. What does an even or odd count tell you about which wall the beam is on?
6. If `p` and `q` both have a common factor, does that change the first corner?

## Traps

- **Reading parity before dividing out the common factor.** Ask: "If both sides are even, what does that tell you about the first corner?" Let them run `reduced-trap`.
- **Forgetting receptor 0.** Ask: "Which corner is the beam on when the count across is odd and the count up is even?" Let them run `zero-receptor`.

## Prerequisites

- Reflection across a line, and copying a shape to undo a reflection.
- Greatest common divisor, and why dividing by it keeps ratios the same.
- Even and odd numbers.
