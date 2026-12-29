## Pattern

A greedy scan from left to right that carries one flag. When a move changes everything after it, remember the move instead of making the change.

## Key insight

Every flip so far reaches the value we are at, and two flips cancel. So one flag, for an odd or even number of flips, says what the value reads now. If it reads as zero, a flip has to start right there.

## Questions that lead there

1. Show `question`. The move in the picture starts at index 1. Which values changed, and which ones can't have?
2. Which moves can change the very first value? What does that say when it is a zero?
3. You are at some index and everything to its left is a one. This value is a zero. Where can the next flip start, and why nowhere else? Show `rewrite`, then step through it.
4. In `rewrite`, count the blue cells. How many would there be for 100,000 values that alternate from zero?
5. Pick one value near the end. What do you need to know to say what it reads now, without looking at the rewritten rows?
6. Show `odd-or-even` with its first stage only. Which columns read as given? Then step through the rest.
7. Which of the earlier flips reach the value you are at? Could one of them have stopped before it?
8. Show `flag-walk`, then step through it. At each step, use the given value and the flag to say whether a new bar appears, before you look.
9. Could a different set of flips do it in fewer moves? Go back to question 3: did the walk ever have a choice?

## Traps

- **Counting the zeros as given.** An earlier flip may already have mended a zero, or broken a one. Let them run `two-zeros`: two zeros, one flip.
- **Counting groups of zeros.** Ask what a flip does to the ones after the group. Let them run `two-moves`: one group, two flips.
- **Turning the flag on and never off.** Ask what a value reads after two flips. Let them run `three-moves`: the third value needs a flip that this version misses.
- **Writing ones into the tail.** A move turns every value over, so the ones in the tail become zeros. Let them run `two-moves` here as well.

## Prerequisites

- A single pass over an array.
- XOR of two bits: the result is one when they differ.
- Saying why a step is forced: what each other choice would break or miss.
