## Pattern

Find the one position that sets the pace, then show that the same count is always enough.

## Key insight

A deci-binary number puts at most a one in any place. So a place holding digit d needs at least d numbers. The largest digit sets the count, and that many numbers can always be built.

## Questions that lead there

1. How many deci-binary numbers does a single digit 7 need?
2. Can one deci-binary number add two to the same place? Why not?
3. Two places hold 3 and 5. What does that say about how many numbers you need?
4. If you use k numbers, how can you split the digits among them so each place gets exactly its digit?
5. Which place decides the answer, and does the leading digit matter?

## Traps

- **Stopping when the leading digit runs out.** Ask: "Does the first digit decide the count, or is a bigger digit further along?" Let them run `leading-small`.
- **Counting the places that hold the largest digit.** Ask: "If the largest digit appears twice, does it need two numbers?" Let them run `repeated-top`.

## Prerequisites

- Reading a number as a string of digits.
- Reasoning about how many numbers a single place needs.
