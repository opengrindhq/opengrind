## Pattern

One pass from left to right, with a count of what still waits for a partner. The pass is greedy: it pairs a closing bracket whenever it can.

## Key insight

A closing bracket pairs for free if an opening bracket is waiting. If none is, it costs exactly one insertion. Each opening bracket still waiting at the end costs one too.

## Questions that lead there

1. Show `question`. Which of these brackets already have a partner, and which don't?
2. Which brackets can you be sure need no insertion? Show `remove-pairs` at its start.
3. What can happen to the brackets on either side once a pair is cut? Step through `remove-pairs`.
4. Look at what is left. Why can none of those brackets pair with each other?
5. How many passes could a deeply nested string need?
6. Now read the string only once. When you reach a closing bracket, what do you need to know about the brackets before it?
7. Does it matter which opening bracket pairs with it? So what is enough to remember?
8. What if nothing is waiting? Show `balance`, then step through it.
9. The string is over. What do the brackets still waiting cost?

## Traps

- **Comparing the totals.** Ask: "Can a closing bracket pair with an opening one that comes later?" Let them run `swapped-pair`, then `net-zero-trap`.
- **Counting only the closing brackets.** Ask what happens to the brackets still waiting when the string ends. Let them run `opens-only`.
- **Letting the count go below zero.** Ask what a count of minus one would let the next opening bracket do. Let them run `swapped-pair`.
- **Cutting pairs only once.** Ask whether new neighbours appear after a cut. Let them run `already-balanced`.

## Prerequisites

- Strings and a single pass over them.
- What makes a string of brackets valid.
