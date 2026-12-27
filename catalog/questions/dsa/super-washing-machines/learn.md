## Pattern

A running total from the left that gives what must cross each gap. The answer is the largest need among the gaps and the machines.

## Key insight

A gap is the only way in or out of the machines on its left, so what must cross it is fixed. That fixes how many dresses each machine has to pass. It passes one a move, and the busiest machine never has to wait, so its count is the answer.

## Questions that lead there

1. Show `question`. How many dresses should each machine end with? When is there no such number?
2. Following every dress is hard. Pick one gap instead. How can dresses get into the machines on its left?
3. Those machines hold 0 together and should hold 8. What must happen at that gap, whatever moves we choose?
4. Show `gaps`, then step through it. For each gap, which machine has to pass the dresses?
5. One machine has 8 dresses to pass. Can we finish in fewer than 8 moves?
6. Show `moves`, then step through it. In the first move one machine has to wait. Why does that cost nothing?
7. Could the busiest machine ever be empty? Where would all its dresses have to come from?
8. So what is the answer, without playing any moves? How would you get each gap's number in one pass? Show `walk`, then step through it.
9. What if one machine passes dresses both ways? Show `both-ways`, then step through it.
10. A machine that is 2 short can sit between two that have 1 extra each. How many moves does it need?

## Traps

- **Taking only the largest surplus.** Ask: "Whose dresses does a machine pass besides its own?" Let them run `chain-of-empties`.
- **Taking only the largest gap.** Ask: "How many dresses can the middle machine pass in one move?" Let them run `heavy-middle`.
- **Counting a shortage as moves.** Ask: "Can a machine receive from both sides at once?" Let them run `example-4`.
- **Losing the sign of the total.** A total below zero still means dresses must cross. Let them run `rising-load`.
- **Skipping the remainder check.** Ask what the share is when 7 dresses go to 3 machines. Let them run `example-3`.

## Prerequisites

- A single pass that keeps a running total.
- Absolute value, and what a negative total stands for.
- Saying why no answer can be smaller, then why that number is enough.
