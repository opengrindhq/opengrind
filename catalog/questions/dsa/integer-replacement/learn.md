## Pattern

A greedy choice: compare where the two moves lead, and take the one that can never be worse.

## Key insight

After an odd number steps either way, it must halve. The two numbers it can land on are side by side, and the even one is never worse. The one exception is landing on 1, which only 3 can do.

## Questions that lead there

1. Show `question`. Which numbers give you a choice, and which don't?
2. How would you find the fewest moves from an odd number with no cleverness at all?
3. Show `both-ways`, then step through it. Why do some numbers have nothing under them?
4. At 15, which side won? At 3, which side won? So is one direction always right?
5. After an odd number steps, what must the next move be?
6. From 45, where does each choice land after that halving? What do you notice about those two numbers?
7. Compare 22 and 23. Which numbers can 23 reach in two moves, and how fast can 22 reach them?
8. So which landing place should you pick? Show `landing`, then step through it.
9. Which odd number can beat the even number beside it, and from where would you land on it?
10. How can you tell from the remainder by 4 which way to go?

## Traps

- **Forgetting that 3 goes down.** Ask: "Count the moves from 3 each way." Let them run `three`.
- **Always going down.** Ask whether going down is always the shorter path from an odd number. Let them run `fifteen`.
- **Overflow at the top.** Ask what the largest number is that the program ever has to hold. In a language with 32-bit integers, let them run `top`.

## Prerequisites

- Division and remainders.
- Recursion that remembers its answers.
- Saying why a greedy choice is safe.
